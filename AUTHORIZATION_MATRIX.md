# Authorization Matrix

Permissions use organization membership plus resource roles. `*` is not an authorization shortcut.

| Capability | Owner | Member | Buyer | Supplier | Compliance Officer | Verification Reviewer | Trade Operations | Finance | Auditor |
|---|---|---|---|---|---|---|---|---|---|
| Organization settings | Manage | View | View | View | View | View | View | View | View |
| Membership/roles | Manage | View | If granted | If granted | No | No | If granted | If granted | View |
| Submit verification | Manage | If granted | If granted | If granted | Prepare | No | If granted | No | View |
| Review verification | No | No | No | No | Consult | Approve/reject | No | No | View |
| Product/listing management | Manage | If granted | No | Manage | View | No | View | No | View |
| Inventory/lot management | Manage | If granted | No | Manage | View | No | View | No | View |
| Create RFQ | Manage | If granted | Create/manage | No | View | No | View | No | View |
| Submit quotation | Manage | If granted | No | Create/manage | View | No | View | No | View |
| Create/adjust order | Manage | If granted | Participate | Participate | View | No | Manage | View | View |
| Compliance evaluation | Manage | If granted | Participate | Participate | Review/manage | No | Manage | No | View |
| Approve compliance exception | No | No | No | No | Authorized role | Authorized role | No | No | View |
| Upload/download documents | According to resource policy | If granted | If shared/participant | If shared/participant | As assigned | As assigned | As assigned | As assigned | View |
| Payment reconciliation | Manage | If granted | Submit evidence | Submit evidence | No | No | View | Manage | View |
| Platform administration | Super admin only | No | No | No | No | No | No | No | No |
| Audit export | No | No | No | No | No | No | No | No | Authorized read-only |

## Sensitive operations
- Verification approval/rejection
- Compliance exception approval
- Cross-tenant document sharing
- Inventory destruction
- Order cancellation or financial adjustment
- Role elevation
- Production environment administration

Sensitive operations require MFA where available, explicit reason, audit event and, where policy requires, dual approval.

## Resource authorization rules
- Buyer cannot read another buyer's RFQ unless invited or permitted by public policy.
- Supplier sees only RFQs where authorized by publication or invitation.
- Orders are visible to buyer, seller and explicitly assigned service partners.
- Documents require resource and document-level authorization in addition to organization membership.
