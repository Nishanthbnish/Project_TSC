# Catalog Database Design

Migration: `20261223174625_Milestone5EnterpriseProductCatalog`

Schema: `catalog`

## Tables
- `product_categories`
- `products`
- `product_aliases`
- `product_variants`
- `attribute_definitions`
- `attribute_options`
- `product_attribute_values`
- `units_of_measure`
- `unit_conversions`
- `product_classifications`
- `product_packaging_options`
- `product_media`
- `product_status_history`

## Integrity
- UUID primary keys.
- Unique category code.
- Unique canonical normalized product name.
- Unique product and variant references.
- Restrict deletion for category and unit relationships.
- Cascade deletion for product-owned aliases, variants, status history and media, with historical transaction retention governed by future modules.
- Concurrency tokens on categories, products and variants.
- Decimal precision: 24,6 for specifications and 24,12 for unit conversion factors.

## Reference Data
The migration seeds 15 reference categories and 9 units of measure. Category records are clearly labelled reference data and contain no fabricated supplier inventory or prices.
