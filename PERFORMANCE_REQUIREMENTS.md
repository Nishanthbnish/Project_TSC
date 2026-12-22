# Performance Requirements

These are engineering acceptance targets, not claimed achievements.

## API targets
- Exact indexed identifier lookup: P95 150 ms
- Standard reads: P95 300 ms
- Standard writes: P95 500 ms
- Complex filtered search: P95 750 ms
- Global search: P95 1 second
- External verification: asynchronous completion

## Frontend targets
- LCP P75 2.5 seconds or better where achievable
- INP P75 200 ms or better
- CLS 0.1 or lower
- Responsive behavior on constrained mobile connections

## Availability
- Initial production target: 99.9%
- Growth objective: 99.95%, subject to budget
- RPO: 15 minutes
- RTO: 2 hours

## Data planning stages

| Stage | Organizations | Users | Listings | Trade records |
|---|---:|---:|---:|---:|
| Initial | 1,000 | 10,000 | 100,000 | 100,000/year |
| Growth | 10,000 | 100,000 | 1M | Millions/year |
| Advanced | 100,000 | 1M | 10M | Tens of millions events |

## Test workloads
- Mixed reads/writes
- Concurrent RFQs and inventory reservations
- Large product catalogs
- Date-range filters
- Permission and document checks
- Synthetic 100K and 1M record datasets

## Reporting
Benchmarks record hardware, database size, index set, dataset characteristics, concurrency and P50/P95/P99. Every claim must be reproducible.

## Database monitoring
- Slow statements
- Index use and duplicates
- Lock waits/deadlocks
- Connection pools
- CPU/memory/storage
- Queue delay and backlog

## Guardrails
- Bounded result sets
- Keyset pagination for large lists
- No unbounded reporting aggregation against production OLTP tables
- No Redis as an authority for financial or inventory state
