# Milestone 5 Catalog ERD

```mermaid
erDiagram
  PRODUCT_CATEGORIES ||--o{ PRODUCT_CATEGORIES : parent
  PRODUCT_CATEGORIES ||--o{ PRODUCTS : categorizes
  PRODUCTS ||--o{ PRODUCT_ALIASES : has
  PRODUCTS ||--o{ PRODUCT_VARIANTS : has
  PRODUCTS ||--o{ PRODUCT_CLASSIFICATIONS : classified_by
  PRODUCTS ||--o{ PRODUCT_PACKAGING_OPTIONS : packaged_as
  PRODUCTS ||--o{ PRODUCT_MEDIA : has
  PRODUCTS ||--o{ PRODUCT_STATUS_HISTORY : audited_by
  ATTRIBUTE_DEFINITIONS ||--o{ ATTRIBUTE_OPTIONS : offers
  ATTRIBUTE_DEFINITIONS ||--o{ PRODUCT_ATTRIBUTE_VALUES : defines
  PRODUCTS ||--o{ PRODUCT_ATTRIBUTE_VALUES : has
  PRODUCT_VARIANTS o|--o{ PRODUCT_ATTRIBUTE_VALUES : overrides
  UNITS_OF_MEASURE ||--o{ ATTRIBUTE_DEFINITIONS : unit
  UNITS_OF_MEASURE ||--o{ UNIT_CONVERSIONS : from
  UNITS_OF_MEASURE ||--o{ UNIT_CONVERSIONS : to
  UNITS_OF_MEASURE ||--o{ PRODUCT_PACKAGING_OPTIONS : capacity

  PRODUCT_CATEGORIES {
    uuid Id PK
    string Code UK
    string Name
    uuid ParentCategoryId FK
  }
  PRODUCTS {
    uuid Id PK
    string Reference UK
    string CanonicalName
    string NormalizedName UK
    uuid CategoryId FK
    string LifecycleStatus
  }
  PRODUCT_VARIANTS {
    uuid Id PK
    uuid ProductId FK
    string Reference UK
  }
  ATTRIBUTE_DEFINITIONS {
    uuid Id PK
    string Code
    string DataType
    uuid CategoryId FK
  }
  UNITS_OF_MEASURE {
    uuid Id PK
    string Code UK
  }
```
