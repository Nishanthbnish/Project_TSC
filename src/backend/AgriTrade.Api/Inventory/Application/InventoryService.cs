using AgriTrade.Api.Audit;
using AgriTrade.Api.Infrastructure.Persistence;
using AgriTrade.Api.Inventory.Contracts;
using AgriTrade.Api.Inventory.Domain;
using AgriTrade.Api.Listings.Application;
using AgriTrade.Api.Shared.Authorization;
using Microsoft.EntityFrameworkCore;

namespace AgriTrade.Api.Inventory.Application;

public sealed class InventoryService(AgriTradeDbContext db)
{
    public async Task<WarehouseResponse> CreateWarehouseAsync(Guid organizationId, Guid userId, CreateWarehouseRequest request, string correlationId, CancellationToken cancellationToken)
    {
        await EnsureAccessAsync(organizationId, userId, OrganizationAccess.InventoryManagers, cancellationToken);

        var warehouse = new Warehouse
        {
            OrganizationId = organizationId,
            Name = request.Name.Trim(),
            WarehouseType = request.WarehouseType.Trim(),
            Country = request.Country.Trim().ToUpperInvariant(),
            StateOrProvince = request.StateOrProvince?.Trim(),
            DistrictOrCity = request.DistrictOrCity?.Trim(),
            Address = request.Address?.Trim(),
            PostalCode = request.PostalCode?.Trim(),
            StorageCapabilities = request.StorageCapabilities?.Trim(),
            ContactInformation = request.ContactInformation?.Trim()
        };

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var sequence = await db.Database.SqlQueryRaw<long>("SELECT nextval('inventory.warehouse_reference_seq') AS \"Value\"").SingleAsync(cancellationToken);
        warehouse.Reference = $"WH-{DateTimeOffset.UtcNow:yyyy}-{sequence:000000}";
        db.Warehouses.Add(warehouse);
        db.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = userId,
            OrganizationId = organizationId,
            EventType = "WarehouseCreated",
            EntityType = "Warehouse",
            EntityId = warehouse.Id.ToString(),
            Result = "Succeeded",
            CorrelationId = correlationId
        });
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return new WarehouseResponse { Id = warehouse.Id, Reference = warehouse.Reference, Name = warehouse.Name, WarehouseType = warehouse.WarehouseType, OperationalStatus = warehouse.OperationalStatus };
    }

    public async Task<InventoryLotResponse> CreateLotAsync(Guid organizationId, Guid userId, CreateInventoryLotRequest request, string correlationId, CancellationToken cancellationToken)
    {
        await EnsureAccessAsync(organizationId, userId, OrganizationAccess.InventoryManagers, cancellationToken);

        var warehouse = await db.Warehouses.AsNoTracking().FirstOrDefaultAsync(item => item.Id == request.WarehouseId && item.OrganizationId == organizationId && item.OperationalStatus == "Active", cancellationToken);
        if (warehouse is null) throw new InventoryForbiddenException("Warehouse not found or not authorized for this organization.");

        var variant = await db.ProductVariants.AsNoTracking().Include(item => item.Product).FirstOrDefaultAsync(item => item.Id == request.ProductVariantId && item.Status == "Active", cancellationToken);
        if (variant is null) throw new InventoryValidationException("The product variant is invalid or inactive.");

        var unit = await db.UnitsOfMeasure.AsNoTracking().FirstOrDefaultAsync(item => item.Id == request.StockUnitId && item.IsActive, cancellationToken);
        if (unit is null) throw new InventoryValidationException("The stock unit is invalid.");

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var sequence = await db.Database.SqlQueryRaw<long>("SELECT nextval('inventory.lot_reference_seq') AS \"Value\"").SingleAsync(cancellationToken);
        var lot = new InventoryLot
        {
            OrganizationId = organizationId,
            Reference = $"LOT-{DateTimeOffset.UtcNow:yyyy}-{sequence:000000}",
            SupplierBatchNumber = request.SupplierBatchNumber?.Trim().ToUpperInvariant(),
            ProductVariantId = request.ProductVariantId,
            WarehouseId = request.WarehouseId,
            LotType = request.LotType.Trim(),
            OriginCountry = request.OriginCountry.Trim().ToUpperInvariant(),
            OriginRegion = request.OriginRegion?.Trim(),
            HarvestDate = request.HarvestDate,
            ProductionDate = request.ProductionDate,
            ReceiptDate = request.ReceiptDate,
            ExpiryDate = request.ExpiryDate,
            StockUnitId = request.StockUnitId,
            PhysicalQuantity = request.PhysicalQuantity,
            ReservedQuantity = 0m,
            QuarantinedQuantity = 0m,
            DamagedQuantity = 0m,
            AvailableQuantity = request.PhysicalQuantity,
            QualityStatus = "PendingReview",
            InventoryStatus = "Active",
            CreatedByUserId = userId
        };

        db.InventoryLots.Add(lot);
        await db.SaveChangesAsync(cancellationToken);

        db.InventoryMovements.Add(new InventoryMovement
        {
            OrganizationId = organizationId,
            InventoryLotId = lot.Id,
            ProductVariantId = lot.ProductVariantId,
            WarehouseId = lot.WarehouseId,
            MovementType = "OpeningBalance",
            Quantity = lot.PhysicalQuantity,
            UnitOfMeasureId = lot.StockUnitId,
            PreviousPhysicalQuantity = 0m,
            ResultingPhysicalQuantity = lot.PhysicalQuantity,
            PreviousAvailableQuantity = 0m,
            ResultingAvailableQuantity = lot.AvailableQuantity,
            BusinessReason = "Opening inventory balance",
            ResponsibleUserId = userId,
            CorrelationId = correlationId
        });
        db.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = userId,
            OrganizationId = organizationId,
            EventType = "InventoryLotCreated",
            EntityType = "InventoryLot",
            EntityId = lot.Id.ToString(),
            Result = "Succeeded",
            CorrelationId = correlationId
        });
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return MapLot(lot);
    }

    public async Task<InventoryLotResponse> AdjustAsync(Guid organizationId, Guid lotId, Guid userId, string movementType, InventoryMutationRequest request, string correlationId, CancellationToken cancellationToken)
    {
        if (movementType is not ("AdjustmentIncrease" or "AdjustmentDecrease" or "Quarantine" or "QuarantineRelease" or "Damage" or "Return"))
            throw new InventoryValidationException("Unsupported inventory movement type.");
        await EnsureAccessAsync(organizationId, userId, OrganizationAccess.InventoryManagers, cancellationToken);

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var lot = await db.InventoryLots.FromSqlInterpolated($"SELECT * FROM inventory.inventory_lots WHERE \"Id\"={lotId} AND \"OrganizationId\"={organizationId} FOR UPDATE")
            .SingleOrDefaultAsync(cancellationToken);
        if (lot is null) throw new InventoryForbiddenException("Inventory lot not found or not authorized for this organization.");

        if (!string.IsNullOrWhiteSpace(request.IdempotencyKey))
        {
            var duplicate = await db.InventoryMovements.AsNoTracking().FirstOrDefaultAsync(item => item.OrganizationId == organizationId && item.IdempotencyKey == request.IdempotencyKey, cancellationToken);
            if (duplicate is not null) throw new InventoryConflictException("A movement with this idempotency key already exists.");
        }

        var previousPhysical = lot.PhysicalQuantity;
        var previousAvailable = lot.AvailableQuantity;

        if (movementType == "AdjustmentIncrease" || movementType == "Return")
        {
            lot.PhysicalQuantity += request.Quantity;
            lot.AvailableQuantity += request.Quantity;
        }
        else if (movementType == "AdjustmentDecrease")
        {
            if (lot.AvailableQuantity < request.Quantity) throw new InventoryConflictException("Adjustment exceeds available stock.");
            lot.PhysicalQuantity -= request.Quantity;
            lot.AvailableQuantity -= request.Quantity;
        }
        else if (movementType == "Quarantine")
        {
            if (lot.AvailableQuantity < request.Quantity) throw new InventoryConflictException("Quarantine exceeds available stock.");
            lot.AvailableQuantity -= request.Quantity;
            lot.QuarantinedQuantity += request.Quantity;
        }
        else if (movementType == "QuarantineRelease")
        {
            if (lot.QuarantinedQuantity < request.Quantity) throw new InventoryConflictException("Release exceeds quarantined stock.");
            lot.QuarantinedQuantity -= request.Quantity;
            lot.AvailableQuantity += request.Quantity;
        }
        else if (movementType == "Damage")
        {
            if (lot.AvailableQuantity < request.Quantity) throw new InventoryConflictException("Damage exceeds available stock.");
            lot.AvailableQuantity -= request.Quantity;
            lot.DamagedQuantity += request.Quantity;
        }

        ValidateBalances(lot);
        lot.UpdatedAtUtc = DateTimeOffset.UtcNow;
        // Physical stock events are never blocked by listing allocations; the allocations shrink instead.
        await LotAllocations.TrimAsync(db, lot, lot.AvailableQuantity, userId, movementType, correlationId, cancellationToken);

        db.InventoryMovements.Add(new InventoryMovement
        {
            OrganizationId = organizationId,
            InventoryLotId = lot.Id,
            ProductVariantId = lot.ProductVariantId,
            WarehouseId = lot.WarehouseId,
            MovementType = movementType,
            Quantity = request.Quantity,
            UnitOfMeasureId = lot.StockUnitId,
            PreviousPhysicalQuantity = previousPhysical,
            ResultingPhysicalQuantity = lot.PhysicalQuantity,
            PreviousAvailableQuantity = previousAvailable,
            ResultingAvailableQuantity = lot.AvailableQuantity,
            BusinessReason = request.Reason,
            ResponsibleUserId = userId,
            IdempotencyKey = request.IdempotencyKey,
            CorrelationId = correlationId
        });
        db.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = userId,
            OrganizationId = organizationId,
            EventType = "InventoryMovementRecorded",
            EntityType = "InventoryLot",
            EntityId = lot.Id.ToString(),
            Result = "Succeeded",
            Details = movementType,
            CorrelationId = correlationId
        });
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return MapLot(lot);
    }

    public async Task<ReservationResponse> ReserveAsync(Guid organizationId, Guid lotId, Guid userId, InventoryReservationRequest request, string correlationId, CancellationToken cancellationToken)
    {
        await EnsureAccessAsync(organizationId, userId, OrganizationAccess.ReservationManagers, cancellationToken);
        if (!string.IsNullOrWhiteSpace(request.IdempotencyKey))
        {
            var existing = await db.InventoryReservations.AsNoTracking().FirstOrDefaultAsync(item => item.OrganizationId == organizationId && item.IdempotencyKey == request.IdempotencyKey, cancellationToken);
            if (existing is not null) return new ReservationResponse { Id = existing.Id, InventoryLotId = existing.InventoryLotId, ReservedQuantity = existing.ReservedQuantity, Status = existing.Status };
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var lot = await db.InventoryLots.FromSqlInterpolated($"SELECT * FROM inventory.inventory_lots WHERE \"Id\"={lotId} AND \"OrganizationId\"={organizationId} FOR UPDATE")
            .SingleOrDefaultAsync(cancellationToken);
        if (lot is null) throw new InventoryForbiddenException("Inventory lot not found or not authorized for this organization.");
        if (lot.InventoryStatus != "Active" || lot.QualityStatus != LotQualityStatus.Released) throw new InventoryConflictException("Only released active lots may be reserved.");
        if (lot.ExpiryDate.HasValue && lot.ExpiryDate.Value <= DateOnly.FromDateTime(DateTime.UtcNow)) throw new InventoryConflictException("Expired lots cannot be reserved.");
        if (lot.AvailableQuantity < request.Quantity) throw new InventoryConflictException("Insufficient available inventory.");
        if (lot.AvailableQuantity - await LotAllocations.ActiveTotalAsync(db, lot.Id, cancellationToken) < request.Quantity)
            throw new InventoryConflictException("The quantity is allocated to listings; release the allocation first.");

        var previousAvailable = lot.AvailableQuantity;
        lot.ReservedQuantity += request.Quantity;
        lot.AvailableQuantity -= request.Quantity;
        lot.UpdatedAtUtc = DateTimeOffset.UtcNow;
        ValidateBalances(lot);

        var reservation = new InventoryReservation
        {
            OrganizationId = organizationId,
            InventoryLotId = lot.Id,
            ReservedQuantity = request.Quantity,
            ReservationPurpose = request.ReservationPurpose.Trim(),
            RelatedOperationReference = request.RelatedOperationReference?.Trim(),
            Status = "Active",
            ResponsibleActorUserId = userId,
            IdempotencyKey = request.IdempotencyKey?.Trim(),
            CorrelationId = correlationId,
            ExpiresAtUtc = request.ExpiresAtUtc
        };
        db.InventoryReservations.Add(reservation);

        db.InventoryMovements.Add(new InventoryMovement
        {
            OrganizationId = organizationId,
            InventoryLotId = lot.Id,
            ProductVariantId = lot.ProductVariantId,
            WarehouseId = lot.WarehouseId,
            MovementType = "Reservation",
            Quantity = request.Quantity,
            UnitOfMeasureId = lot.StockUnitId,
            PreviousAvailableQuantity = previousAvailable,
            ResultingAvailableQuantity = lot.AvailableQuantity,
            BusinessReason = request.ReservationPurpose,
            RelatedOperationReference = request.RelatedOperationReference,
            ResponsibleUserId = userId,
            IdempotencyKey = request.IdempotencyKey,
            CorrelationId = correlationId
        });
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return new ReservationResponse { Id = reservation.Id, InventoryLotId = lot.Id, ReservedQuantity = reservation.ReservedQuantity, Status = reservation.Status };
    }

    public async Task<ReservationResponse> ReleaseReservationAsync(Guid organizationId, Guid reservationId, Guid userId, string? reason, string correlationId, CancellationToken cancellationToken)
    {
        await EnsureAccessAsync(organizationId, userId, OrganizationAccess.ReservationManagers, cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var reservation = await db.InventoryReservations.FromSqlInterpolated($"SELECT * FROM inventory.inventory_reservations WHERE \"Id\"={reservationId} AND \"OrganizationId\"={organizationId} FOR UPDATE")
            .SingleOrDefaultAsync(cancellationToken);
        if (reservation is null) throw new InventoryForbiddenException("Reservation not found or not authorized for this organization.");
        if (reservation.Status != "Active")
            return new ReservationResponse { Id = reservation.Id, InventoryLotId = reservation.InventoryLotId, ReservedQuantity = reservation.ReservedQuantity, Status = reservation.Status };

        var lot = await db.InventoryLots.FromSqlInterpolated($"SELECT * FROM inventory.inventory_lots WHERE \"Id\"={reservation.InventoryLotId} AND \"OrganizationId\"={organizationId} FOR UPDATE")
            .SingleOrDefaultAsync(cancellationToken);
        if (lot is null) throw new InventoryForbiddenException("Inventory lot not found.");

        var previousAvailable = lot.AvailableQuantity;
        lot.ReservedQuantity -= reservation.ReservedQuantity;
        lot.AvailableQuantity += reservation.ReservedQuantity;
        ValidateBalances(lot);
        reservation.Status = "Released";
        reservation.ReleasedAtUtc = DateTimeOffset.UtcNow;

        db.InventoryMovements.Add(new InventoryMovement
        {
            OrganizationId = organizationId,
            InventoryLotId = lot.Id,
            ProductVariantId = lot.ProductVariantId,
            WarehouseId = lot.WarehouseId,
            MovementType = "ReservationRelease",
            Quantity = reservation.ReservedQuantity,
            UnitOfMeasureId = lot.StockUnitId,
            PreviousAvailableQuantity = previousAvailable,
            ResultingAvailableQuantity = lot.AvailableQuantity,
            BusinessReason = reason,
            RelatedOperationReference = reservation.RelatedOperationReference,
            ResponsibleUserId = userId,
            CorrelationId = correlationId
        });
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return new ReservationResponse { Id = reservation.Id, InventoryLotId = reservation.InventoryLotId, ReservedQuantity = reservation.ReservedQuantity, Status = reservation.Status };
    }

    private async Task EnsureAccessAsync(Guid organizationId, Guid userId, string[] roles, CancellationToken cancellationToken)
    {
        if (!await OrganizationAccess.HasRoleAsync(db, organizationId, userId, roles, cancellationToken))
            throw new InventoryForbiddenException("The user does not have an authorized inventory role in this organization.");
    }

    private static void ValidateBalances(InventoryLot lot)
    {
        if (lot.PhysicalQuantity < 0m || lot.ReservedQuantity < 0m || lot.QuarantinedQuantity < 0m || lot.DamagedQuantity < 0m || lot.AvailableQuantity < 0m)
            throw new InventoryConflictException("Inventory quantity cannot be negative.");
        var classified = lot.ReservedQuantity + lot.QuarantinedQuantity + lot.DamagedQuantity + lot.AvailableQuantity;
        if (lot.PhysicalQuantity != classified)
            throw new InventoryConflictException("Physical quantity does not reconcile with reserved, quarantined, damaged and available quantities.");
    }

    private static InventoryLotResponse MapLot(InventoryLot lot) => new()
    {
        Id = lot.Id,
        Reference = lot.Reference,
        SupplierBatchNumber = lot.SupplierBatchNumber,
        OrganizationId = lot.OrganizationId,
        WarehouseId = lot.WarehouseId,
        ProductVariantId = lot.ProductVariantId,
        PhysicalQuantity = lot.PhysicalQuantity,
        ReservedQuantity = lot.ReservedQuantity,
        QuarantinedQuantity = lot.QuarantinedQuantity,
        DamagedQuantity = lot.DamagedQuantity,
        AvailableQuantity = lot.AvailableQuantity,
        QualityStatus = lot.QualityStatus,
        InventoryStatus = lot.InventoryStatus
    };
}

public abstract class InventoryExceptionBase(string message) : Exception(message);
public sealed class InventoryValidationException(string message) : InventoryExceptionBase(message);
public sealed class InventoryConflictException(string message) : InventoryExceptionBase(message);
public sealed class InventoryForbiddenException(string message) : InventoryExceptionBase(message);
