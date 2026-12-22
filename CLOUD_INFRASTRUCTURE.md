# Cloud Infrastructure

## Target
Microsoft Azure is preferred, subject to current region, data residency, privacy and cost review.

## Initial topology
- Containerized Next.js frontend
- Containerized ASP.NET Core modular monolith
- Azure Database for PostgreSQL Flexible Server
- Azure Blob Storage
- Azure Key Vault
- Azure Monitor/Application Insights
- Managed identity and private network boundaries where cost-effective
- Azure Service Bus only when justified by workload

## Local development
- Docker Compose
- PostgreSQL
- Object-storage emulator or approved local replacement
- Identity development adapter only for test environments

## Environments
- Development
- Testing
- Staging
- Production

## Scaling boundaries
- Start with a single application deployment and appropriately sized PostgreSQL.
- Scale application replicas before introducing service extraction.
- Add read replicas, caching or search infrastructure only after measured need.
- Do not introduce Kubernetes in the initial architecture.

## Networking and availability
- HTTPS everywhere
- Managed certificates
- Web Application Firewall/Front Door when justified
- Private database connectivity where practical
- Backups and point-in-time recovery
- Health/liveness/readiness checks

## Infrastructure policy
No paid cloud provisioning or production deployment without explicit approval. Infrastructure as code is required before environment deployment.
