# Verification State Machine

## States

- Draft
- Submitted
- Assigned
- UnderReview
- AdditionalInformationRequired
- Resubmitted
- Approved
- Rejected
- Expired
- Suspended
- Withdrawn

## Implemented transitions

- Draft → Submitted
- AdditionalInformationRequired → Resubmitted
- Submitted/Resubmitted → Approved
- Submitted/Resubmitted → Rejected
- Submitted/Resubmitted → AdditionalInformationRequired
- Submitted/Resubmitted → Suspended

## Transition requirements

Every implemented transition records:

- Previous status
- New status
- Acting user
- Reason
- Correlation identifier
- Timestamp

Application decisions are restricted to authorized MFA-enabled verification administrators or super administrators.
