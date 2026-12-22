# Cost Optimization

## Operating principle
Founder-funded delivery should prioritize local/open-source development and delay expensive managed services until a measurable requirement exists.

## Initial cost controls
- Bounded autoscaling
- Environment budgets and alerts
- Scheduled shutdown or smaller tiers for development/test environments
- Database sizing based on workload tests
- Blob lifecycle and retention policies
- Log sampling and retention limits
- API and AI quotas
- Third-party integration budgets

## Deferred spend
- Redis: defer until caching benchmarks prove benefit
- AI Search: defer until PostgreSQL search is insufficient
- Azure AI Document Intelligence/OpenAI: defer until validated workflows and budgets exist
- Kubernetes: not needed for initial stages
- Multi-region high availability: defer until availability objective and business need justify cost

## Required estimates
Before infrastructure approval, prepare separate estimates for:
- Local/development
- Pilot production
- Growth production
- High-availability enterprise production

## Cost accounting
Track infrastructure per environment and external integration usage per organization/workload where appropriate. Do not include gross merchandise value as platform revenue.
