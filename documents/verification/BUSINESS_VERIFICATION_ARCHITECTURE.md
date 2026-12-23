# Business Verification Architecture

## Scope

Milestone 4 implements organization-level business verification and secure evidence management. It does not implement shipment-level customs compliance or government certification.

## Domain model

- `VerificationRequirement`: configured, versioned organizational evidence requirement.
- `VerificationRequirementVersion`: exact applicability and evidence definition for a requirement version.
- `VerificationApplication`: organization verification workflow.
- `VerificationApplicationRequirement`: requirement-specific application state.
- `VerificationEvidence`: evidence linked to an application requirement and document.
- `VerificationDecision`: overall administrator decision and source context.
- `VerificationStateHistory`: append-only state transition audit.
- `VerificationInformationRequest`: administrator information request foundation.
- `TradingEligibilityEvaluation`: scoped eligibility result by capability.

## State machine

Draft → Submitted → Assigned → UnderReview → AdditionalInformationRequired → Resubmitted → Approved/Rejected/Suspended/Withdrawn.

Implemented transitions:
- Draft → Submitted
- Submitted or Draft →? Resubmitted after AdditionalInformationRequired (code supports Resubmitted)
- Submitted → Approved/Rejected/AdditionalInformationRequired/Suspended

Invalid transitions are rejected by controller state checks and persisted state history.

## Requirement applicability

Milestone 4 seeds one clearly labelled demonstration requirement:

- Code: `DEMO-BUSINESS-REGISTRATION`
- Classification: Mandatory
- Blocking: true
- Demonstration: true
- Official source: local demonstration only

The seed is not government, legal or regulatory evidence. Production rules require reviewed publication and authoritative source references.

## Trading eligibility

The eligibility service evaluates approved verification applications and returns capability-level results for:

- BrowseMarketplace
- CreatePurchaseRequirement
- PublishSupplierListing
- RespondToRfq

The result is scoped to platform participation and does not represent customs, export or shipment clearance.
