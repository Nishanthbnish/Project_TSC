# Milestone 6 Listings and Inventory Architecture

## Modules
- Listings: supplier offer, specification, price tier, market and status history.
- Inventory: warehouse, lot, movement and reservation.
- Cross-module listing-lot allocation.

## Selected inventory model
InventoryLot is authoritative for physical, reserved, quarantined, damaged and available quantities. Available quantity is calculated as physical minus reserved, quarantined and damaged. Stock movements and reservation records are append/transaction history supporting reconciliation.

## Concurrency
Reservation, adjustment and release operations begin database transactions and row-lock the inventory lot. Reservation release also row-locks the reservation. Idempotency keys prevent retry duplication.

## Supplier eligibility
Publication calls the centralized `TradingEligibilityService.IsEligibleAsync(..., "PublishSupplierListing", ...)`. Listing application services also require active organization membership and an approved supplier-side business role.

## Scope boundaries
No public marketplace matching, RFQ, quotation, order, payment or shipment implementation is included.
