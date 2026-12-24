# Inventory Reservation and Concurrency Design

## Invariants
- Physical quantity >= 0.
- Reserved, quarantined and damaged quantities >= 0.
- Available quantity >= 0.
- Physical quantity = reserved + quarantined + damaged + available.

## Reservation flow
1. Return an existing reservation for an identical organization/idempotency key.
2. Begin PostgreSQL transaction.
3. Lock lot row with `FOR UPDATE`.
4. Reject inactive, pending, quarantined or expired lots.
5. Reject insufficient available quantity.
6. Move quantity from available to reserved.
7. Insert reservation and movement atomically.
8. Commit.

## 800 kg competition
Two 800 kg reservations against 1,000 kg available serialize on the lot row. The first can reserve 800; the second observes 200 and is rejected. Final available quantity remains 200.

## Release flow
Lock reservation, then lock lot, verify active state, restore available quantity and release reservation atomically. Repeated release is idempotent.
