# Compliance Engine Design

## Purpose
Evaluate traceable, time-aware trade requirements without claiming government certification or legal guarantees.

## Rule model
Each rule version contains:
- ID and immutable version
- Name and description
- Regulatory authority and official source reference
- Jurisdiction
- Applicability conditions
- Product/business-role/facility/shipment scope
- Evidence requirements
- Mandatory or conditional classification
- Severity and blocking/advisory status
- Effective, expiry and review dates
- Verification method, publication status and reviewer

## Rule lifecycle
Draft → Reviewed → Published; Published may become Superseded or Retired. Only published rule versions execute for production transactions.

## Evaluation inputs
- Origin and destination country
- Product classification and processing method
- Organization role
- Facility
- Shipment type and packaging
- Trade-agreement context
- Effective date
- Quantity/value only when legally relevant
- Evidence identifiers and verification state

## Evaluation outputs
- Applicable
- Not applicable
- Evidence missing
- Evidence under review
- Passed
- Failed
- Expired
- Specialist review required
- Unable to determine

## Transaction behavior
- Store exact rule version and evaluation inputs.
- Mandatory failed, missing or unable-to-determine results prevent internal export-ready status.
- Exceptions require authorized reviewer approval and reason.
- Open transaction reevaluation follows an approved policy and does not silently overwrite historical evaluations.

## Source policy
Authoritative sources are recorded only after source availability and permitted access are confirmed. India domestic and India–US initial packs require specialist review.

## AI integration
AI may summarize or retrieve reviewed source content only. Extracted values remain unverified until reviewed. Every answer must include source, context and effective date; insufficient information returns unable to determine.
