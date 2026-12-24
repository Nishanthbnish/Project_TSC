# Milestone 6 ERD

```mermaid
erDiagram
  ORGANIZATIONS ||--o{ SUPPLIER_LISTINGS : owns
  PRODUCT_VARIANTS ||--o{ SUPPLIER_LISTINGS : offered_as
  UNITS_OF_MEASURE ||--o{ SUPPLIER_LISTINGS : quantity_unit
  SUPPLIER_LISTINGS ||--o{ LISTING_SPECIFICATIONS : defines
  SUPPLIER_LISTINGS ||--o{ LISTING_PRICE_TIERS : prices
  SUPPLIER_LISTINGS ||--o{ LISTING_MARKETS : serves
  SUPPLIER_LISTINGS ||--o{ LISTING_STATUS_HISTORY : audited_by
  SUPPLIER_LISTINGS ||--o{ LISTING_LOT_ALLOCATIONS : allocates
  ORGANIZATIONS ||--o{ WAREHouses : owns
  WAREHouses ||--o{ INVENTORY_LOTS : stores
  PRODUCT_VARIANTS ||--o{ INVENTORY_LOTS : identifies
  INVENTORY_LOTS ||--o{ INVENTORY_MOVEMENTS : ledger
  INVENTORY_LOTS ||--o{ INVENTORY_RESERVATIONS : reserved_by
  INVENTORY_LOTS ||--o{ LISTING_LOT_ALLOCATIONS : allocated_to

  SUPPLIER_LISTINGS {
    uuid Id PK
    string Reference UK
    uuid OrganizationId FK
    uuid ProductVariantId FK
    string SupplierSku
    string Status
  }
  WAREHouses {
    uuid Id PK
    string Reference UK
    uuid OrganizationId FK
    string OperationalStatus
  }
  INVENTORY_LOTS {
    uuid Id PK
    string Reference UK
    uuid OrganizationId FK
    uuid WarehouseId FK
    uuid ProductVariantId FK
    decimal AvailableQuantity
  }
  INVENTORY_RESERVATIONS {
    uuid Id PK
    uuid OrganizationId FK
    uuid InventoryLotId FK
    decimal ReservedQuantity
    string Status
  }
```
