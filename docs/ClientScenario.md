# K-01 | Client interview and walkthrough guide

**Status — prepared for discussion.** The answers are AI-assisted working assumptions and course constraints. No interview has been recorded. Ask each question first, then compare the participant's answer with the proposed behavior.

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

**Start.** In a proposed future test fixture, Hazel, rabbit #3, is available. Two Submitted applications A and B exist. Two authorized reviewers have the cases open.

1. Try to approve A using an applicant account. Confirm that both cases remain Submitted.
2. Have the reviewers approve A and B at the same time.
3. Reload the cases and placement record. Repeat the losing request.
4. In a separate fresh fixture, reject A while B is pending.

**Proposed outcome.** One approval succeeds, Hazel becomes Adopted and the other case closes with a recorded reason. The retry cannot create another placement. In the separate rejection case, B remains Submitted and Hazel stays Available. Ask whether the applicant-facing explanations are clear.

## Session log

Pending direct interaction. Add one entry per actual exchange, including a written exchange if used.

| Date and channel | Participants and roles | Question or scenario | Actual finding or unresolved issue | Decision and affected ID | Owner and follow-up |
| --- | --- | --- | --- | --- | --- |
| Pending | Unconfirmed | Q1–Q7 | No feedback recorded | Open | K-01 coordinator |

If feedback is unavailable, record the actual contact attempt and the assumption still in use. Record independent review findings in the [review log](RequirementsDecisions.md#independent-review).
