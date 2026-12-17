# K-01 | Requirements and decision register

**Draft for K-03.** The identifiers below are local to K-01. Sources D1–D6 appear in the [document analysis](DocumentAnalysis.md). Q1–Q7 appear in the [interview guide](ClientScenario.md). A course constraint is mandatory. A proposal still needs validation.

## Candidate rules

| ID | Rule and status | Source | Verification |
| --- | --- | --- | --- |
| K01-R1 | Show animal details and availability. K-04 implements a fixed catalog. Record editing remains open. | D1, D4, Q2 | K-04 listing test and walkthrough A |
| K01-R2 | Accept a valid application only for an available animal. Store a unique reference and Submitted status. Implemented in K-04 for the current catalog. | D3 UR-01, D4–D6, Q3 | Walkthroughs A and B, including restart |
| K01-R3 | Only authorized staff may approve or reject. Mandatory, pending implementation. | D1, D3 SR-01, Q4 | K-05, T1–T2 |
| K01-R4 | At most one finalized placement per animal. Mandatory. Immediate finalization on approval is proposed. | D1, D3 SR-02, Q1, Q5 | K-06A, T3–T5 |
| K01-R5 | Close other Submitted cases for the adopted animal. Rejecting one case leaves other cases untouched. Proposed. | D1, Q6 | K-06A, T3–T4 |
| K01-R6 | Preserve application and decision history. Mandatory. Proposed fields are case reference, old and new status, actor, timestamp and reason. Restrict full history to authorized staff and applicant views to their own status. | D1, D5, Q1, Q7 | K-06B, T6 |

## Proposed state model

An application and an animal have separate states. A placement is a durable link from one animal to one approved application. K-04 currently supports Submitted and a catalog availability flag. The remaining transitions describe intended behavior.

| Event | Application transition | Animal transition | Actor and condition |
| --- | --- | --- | --- |
| Submit | New → Submitted | Available → Available | Applicant supplies valid input for an existing available animal. |
| Reject | Submitted → Rejected | Available → Available | Authorized staff reject this case only. |
| Approve and place | Submitted → Approved | Available → Adopted | Authorized staff approve an unplaced animal. Create one placement. |
| Close competing cases | Other Submitted → Closed | Adopted → Adopted | System acts within the same successful approval, for this animal only. |

Approved, Rejected and Closed are terminal in this draft. Unavailable blocks submissions and approvals. Adopted blocks new applications and further placements. The catalog may start with Unavailable animals. Who may temporarily suspend or reopen an animal and how to handle existing cases during suspension are open questions. Until resolved, decline unsupported transitions.

## Decision table

Evaluate rows in order using the current stored state. For a refused operation, leave applications, placements and case history unchanged.

| Priority | Condition | Result |
| --- | --- | --- |
| 1 | Approval or rejection without staff authority | Deny the decision before disclosing case details. |
| 2 | Requested animal or application does not exist | Return a missing-record result. |
| 3 | Submission has invalid input | Show a validation error. |
| 4 | Animal is unavailable, adopted or already placed | Refuse the operation. |
| 5 | Valid submission for an available animal | Create one Submitted case and return its reference. |
| 6 | Decision targets a case outside Submitted | Refuse the transition. |
| 7 | Authorized rejection of a Submitted case | Record rejection and preserve other cases. |
| 8 | Authorized approval of a Submitted case | Save approval, placement, competing closures and history together. |
| 9 | Any other transition | Refuse the transition. |

Recheck eligibility at the point of writing. An approval must either persist all related changes together or leave the previous state intact. A concurrent submission saved first must be included in the closure step. A submission arriving after placement must fail. The existing JSON implementation has yet to demonstrate these guarantees.

## Planned acceptance tests

| Test | Action | Observable result |
| --- | --- | --- |
| T1 | Attempt both decisions as an applicant. | Both fail. Reloading shows the original case and no placement. |
| T2 | Try to approve a rejected case for an available animal. | The case stays Rejected and no placement appears. |
| T3 | Reject A with B pending for the same animal. | Only A changes. B stays Submitted and the animal stays Available. |
| T4 | Race two authorized approvals for the same available animal. | Exactly one succeeds under normal operation. After restart, one placement links to the Approved case, its competitor is Closed and unrelated cases are unchanged. |
| T5 | Retry approval after placement and race a new submission against placement. | No duplicate placement or new pending case survives. Verify the stored result in both orderings. |
| T6 | Read history after a decision and restart, then try another applicant's reference. | Authorized staff see ordered events with actors and times. Applicants cannot read another person's case. |

## Decision and change log

| Item | Working decision | Status and next action |
| --- | --- | --- |
| DEC-01 | Finalize placement on approval to keep staff work to one action. | Project owner preference. Validate Q5 before baselining. |
| DEC-02 | Close competing cases and explain why. | Proposal. Validate Q6 and the wording in walkthrough C. |
| DEC-03 | Separate applicant status from staff history. | Proposal. Resolve identity and access questions Q4 and Q7. |
| CHG-01 | Consider an additional staff review criterion before placement. | Future K-07 exercise only. If approved, preserve the previous baseline and link the request, impact, changed rules, tests and review. |

## Independent review

**Pending.** Ask an instructor, another team or an agreed independent role-player to review a named revision. Check validity, consistency, completeness, realism, verifiability, comprehensibility and traceability. Walk through T4 and the unresolved suspension case. Record disagreements even if no change is accepted.

| Date and reviewer role | Revision | Rule and finding | Decision and rationale | Owner and verification |
| --- | --- | --- | --- | --- |
| Pending | Unassigned | No findings recorded | Open | K-01 coordinator |

Hand the reviewed decisions and any remaining assumptions to K-03. Keep the dated feedback and revised baseline linked for K-08.
