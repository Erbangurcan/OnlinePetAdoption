# K-01 | Client interview and walkthrough guide

**Status — prepared for discussion.** The answers are AI-assisted working assumptions and course constraints. This guide was written before the client session. The recorded answers are in [ValidationEvidence.md](ValidationEvidence.md), section 4. Walkthroughs A to E were updated on 25 December 2026 (K-21) to match the implemented rules. Ask each question first, then compare the participant's answer with the proposed behavior.

## Seven questions for the Adoption Coordinator

| ID | Question | Provisional answer and source | Candidate |
| --- | --- | --- | --- |
| Q1 | How do you handle applications today, and where do errors occur? | A manual process might leave staff working from different lists. Ask for an example before treating this as a finding. | K01-R4, K01-R6 |
| Q2 | Which details help applicants decide whether to apply? | Show name, species, description and availability, as in the K-04 catalog. Confirm whether staff need to edit records. | K01-R1 |
| Q3 | What should happen if availability changes while a form is open? | Recheck on submission and save nothing if the animal is unavailable. K-04 already rejects an unavailable animal. | K01-R2 |
| Q4 | Who can approve or reject, and how is that authority granted? | Topic 16 limits decisions to authorized staff. How the shelter assigns and revokes access is open. | K01-R3 |
| Q5 | Does approval immediately finalize placement? | The project owner prefers one action. Confirm whether staff need a separate handover check. | K01-R4 |
| Q6 | What happens to other pending applications for the same animal? | Propose closing them with a placement reason. Keep an explicit rejection distinct. | K01-R5 |
| Q7 | Which events can applicants and staff see? | Propose own status for applicants and full case history for authorized staff. K-04 has a reference-based receipt without ownership checks. | K01-R6 |

## Walkthrough A — submit and return

**Start.** Milo, dog #1, is available. Use synthetic applicant ID A-101.

1. Find Milo in the catalog and open the form.
2. Submit A-101, save the receipt address and restart the application.
3. Reopen the address. Ask what the displayed status means.

**Expected outcome.** The same reference shows Milo and Submitted. The animal is still available. A submission makes no placement commitment. With a blank applicant ID the form should show a validation error and save nothing.

## Walkthrough B — an unavailable animal

**Start.** Luna, cat #2, is unavailable. Record the initial application count.

1. Check whether the catalog offers an application link for Luna.
2. Attempt a direct submission with otherwise valid input.
3. Compare the stored count with the initial count.

**Expected outcome.** No application link is offered. The submission returns HTTP 409 and the count stays unchanged. An unknown animal ID instead returns HTTP 404.

## Walkthrough C — competing staff decisions

**Start.** Hazel, rabbit #3, is available. Two Submitted applications A and B exist. Two authorized reviewers have the cases open.

1. Try to approve A using an applicant account. Confirm that both cases remain Submitted.
2. Have the reviewers approve A and B at the same time.
3. Reload the cases and placement record. Repeat the losing request.
4. In a separate run with fresh data, reject A while B is pending.

**Expected outcome.** One approval succeeds, Hazel becomes Adopted and the other case closes with a recorded reason. The retry cannot create another placement. In the separate rejection case, B remains Submitted and Hazel stays Available. Ask whether the applicant-facing explanations are clear.

## Walkthrough D — temporary closure

**Start.** Milo, dog #1, is available and has two Submitted applications, A and B. A staff member is signed in.

1. Close Milo to applications on the staff page.
2. Open the catalog and try to submit a third application for Milo.
3. Look for the approval of A on the staff page. Restart the application and reload the page.
4. Reopen Milo and approve A.

**Expected outcome.** The catalog shows "Temporarily closed" and no application link. The third application returns HTTP 409 and is not stored. A and B stay Submitted, and the staff page offers no approval until Milo is reopened, also after the restart. A direct approval request is refused. After step 4, A is Approved and B is Closed. Requirements: UR-07, SR-15.

## Walkthrough E — cancelled placement

**Start.** Milo is Adopted. Application A is Approved and B is Closed.

1. Cancel the placement of A with the reason "The applicant did not come".
2. Open the receipts of A and B.
3. Cancel the placement of A again.
4. Submit a new application for Milo and approve it.

**Expected outcome.** A is Cancelled and its receipt shows the reason, but not the staff ID. B stays Closed. The catalog shows Milo as Available. The repeated cancellation returns HTTP 409 and changes nothing. The new application is placed. Requirements: UR-05, SR-11, SR-14.

## Session log

The actual exchanges are recorded in [ValidationEvidence.md](ValidationEvidence.md), section 4.

| Date and channel | Participants and roles | Question or scenario | Actual finding or unresolved issue | Decision and affected ID | Owner and follow-up |
| --- | --- | --- | --- | --- | --- |
| 22 and 23 December 2026, written | Erban Gürcan in the simulated Adoption Coordinator role | Q4–Q11 | See ValidationEvidence.md | See ValidationEvidence.md | Efe (K-13) |
| 26 December 2026 | Erban Gürcan in the simulated Adoption Coordinator role | Findings AF-01 to AF-15 | See [AcceptanceEvidence.md](AcceptanceEvidence.md), section 3 | Conditional acceptance, both conditions met | Efe (K-25) |
| Pending | Unconfirmed | Q1–Q3 | No separate answer recorded | The rules for the catalog and unavailable animals were confirmed (SR-01, SR-02) | None. Scenario B passed in K-25 |

If feedback is unavailable, record the actual contact attempt and the assumption still in use. Record independent review findings in the [review log](RequirementsDecisions.md#independent-review).
