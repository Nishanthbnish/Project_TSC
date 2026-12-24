# Milestone 5 Catalog API

## Public reads
- `GET /api/v1/catalog/categories?activeOnly=true`
- `GET /api/v1/catalog/products?q=&reference=&categoryId=&status=&createdFrom=&createdTo=&pageSize=&cursor=`
- `GET /api/v1/catalog/products/{productId}`
- `GET /api/v1/catalog/attributes?categoryId=`
- `GET /api/v1/catalog/media/{mediaId}`

## MFA catalog administration
- `POST /api/v1/catalog/categories`
- `PUT /api/v1/catalog/categories/{categoryId}`
- `POST /api/v1/catalog/products`
- `PUT /api/v1/catalog/products/{productId}`
- `POST /api/v1/catalog/products/{productId}/review`
- `POST /api/v1/catalog/products/{productId}/variants`
- `POST /api/v1/catalog/attributes`
- `POST /api/v1/catalog/products/{productId}/media`

Mutations require authentication, antiforgery and the catalog/administrator MFA policy. Public writes are not permitted.
