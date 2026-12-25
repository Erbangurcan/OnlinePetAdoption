# K-13 | Validation evidence

- Card: K-13 ([#25](https://github.com/Erbangurcan/OnlinePetAdoption/issues/25)). Owner: Efe.
- Requirements under validation: [Requirements.md](Requirements.md) version 0.4 and [Models.md](Models.md) version 0.2 for the client session, Requirements.md 0.8 for the independent review. The results are in version 1.0.
- Status: **Complete.** Simulated client decisions of 22 and 23 December 2026 are in section 4, the independent review of 23 December 2026 is in section 5.

## 1. Walkthrough: competing applications and staff approval

Run on a local test instance of `main` with synthetic data. Use synthetic applicant IDs only.

| Step | Action | What the participant should see | Requirements |
|---|---|---|---|
| 1 | Submit two applications for Milo (dog #1): A-101 and A-102. | Two receipts, both Submitted. | SR-02, SR-04 |
| 2 | Without signing in, try to open the staff page. | Redirect to staff sign-in. No case details shown. | SR-06, SR-07 |
| 3 | Sign in as staff and approve A-101. | A-101 Approved. A-102 Closed with the reason "Closed because this animal was adopted." | SR-09, SR-11 |
| 4 | Try to approve A-102. | Refused, nothing changes. | SR-08, SR-10 |
| 5 | Open the catalog. Restart the application and reopen both receipts. | Milo shows Adopted with no application link. Both receipts are unchanged after the restart. | SR-05, SR-10 |
| 6 | Ask: are the receipt texts clear to an applicant? | Record the answer. | UR-03, SR-12 |

## 2. Potential changes to discuss

| ID | Potential change | Why it comes up | Affected requirements | Status |
|---|---|---|---|---|
| CR-01 | Refuse a second Submitted application from the same applicant for the same animal. | Q9: the current code allows duplicates, which adds noise to the staff queue. | SR-04, FS-01, decision table row 5, Q9 | Agreed on 22 December 2026, implemented in K-07 ([PR #40](https://github.com/Erbangurcan/OnlinePetAdoption/pull/40)) |
| CR-02 | Let staff temporarily close an animal to new applications (for example for medical care). Its Submitted applications are kept, and cannot be approved until the animal is reopened. The first proposal was to close them. | Q8: suspension is not supported, so staff cannot stop new applications without a placement. | SR-01, SR-08, BR-01, state model, Q8 | Agreed with this change on 22 December 2026, implemented in K-17 ([PR #57](https://github.com/Erbangurcan/OnlinePetAdoption/pull/57)) |
| CR-03 | Let authorized staff make an animal available again when the approved applicant does not come or withdraws. Applications that were closed stay closed. | Q10: found by the independent reviewer (IR-04). | SR-09, SR-10, SR-11, UR-05, state model | Agreed on 23 December 2026, implemented in K-18 ([PR #63](https://github.com/Erbangurcan/OnlinePetAdoption/pull/63)) |
| CR-04 | Compare applicant IDs without letter case. | Q11: found by the independent reviewer (IR-02). | SR-04, CR-01 | Agreed on 23 December 2026, implemented in K-07 ([PR #43](https://github.com/Erbangurcan/OnlinePetAdoption/pull/43)) |

Only confirmed changes go to K-07 ([#12](https://github.com/Erbangurcan/OnlinePetAdoption/issues/12)) with the affected rule and acceptance criterion.

## 3. Questions for the simulated client

Ask each question before showing the team's current assumption. The IDs refer to [Requirements.md section 13](Requirements.md#13-open-questions). The CR questions include the points raised in the K-07 change analysis ([PR #35](https://github.com/Erbangurcan/OnlinePetAdoption/pull/35)).

| ID | Question |
|---|---|
| Q4 | Who may approve or reject applications, and how should this access be granted and revoked? |
| Q5 | Does an approval place the animal immediately, or is a separate handover confirmation needed? |
| Q6 | What should happen to the other pending applications for the same animal after an approval? |
| Q7 | What should an applicant be able to see about their application? |
| Q9, CR-01 | May the same applicant apply twice for the same animal? If not, is the second one refused, or is the applicant sent to the existing receipt? |
| CR-01 | May an applicant apply again after a rejection? Are IDs that differ only in letter case the same applicant? |
| Q8, CR-02 | May staff close an animal to new applications, for example during medical care? Who may do this and reopen it? |
| CR-02 | Are its open applications closed or kept until the animal returns? What reason should the applicant see? |

## 4. Client session log

| Date | Participant and role | Format | Questions covered | Findings | Decisions | Open items |
|---|---|---|---|---|---|---|
| 2026-12-22 | Erban Gürcan, team member, in the Adoption Coordinator role | Written exchange with AI assistance. Erban evaluated and approved the answers. | Q4–Q9, CR-01, CR-02 | See the decisions below | CR-01 and CR-02 agreed | Listed below |
| 2026-12-23 | Erban Gürcan, same role | Written comments on [PR #29](https://github.com/Erbangurcan/OnlinePetAdoption/pull/29) | Q10, Q11 | Confirmed that this section records his role and decisions correctly | CR-03 and CR-04 agreed | None |
| 2026-12-25 | Erban Gürcan, same role | Written comment on [#49](https://github.com/Erbangurcan/OnlinePetAdoption/issues/49) | Follow-up to Q10 | Confirmed the four points that the team proposed | See the CR-03 follow-up below | None |

Efe had the final decisions by 23:37 and the last three answers by 23:58 (message times). The exact time of the session was not recorded.

| ID | Decision |
|---|---|
| Q4 | Only authorized staff approve or reject. The system administrator opens and closes staff accounts. |
| Q5 | Staff approval finalizes the placement. An earlier draft answer, which finalized it at handover, was withdrawn. |
| Q6 | Approval closes the other pending applications for the same animal automatically. |
| Q7 | Anyone who has the unique application link can see the status and limited history. Staff identities are shown to authorized staff only. |
| Q8, CR-02 | Authorized staff can temporarily close an animal to applications. Existing applications are kept, but cannot be approved until the animal is reopened. |
| Q9, CR-01 | The same applicant cannot have more than one active application for the same animal. |
| Q10, CR-03 | If the approved applicant does not come or withdraws, authorized staff can make the animal available again. Previously closed applications stay closed. |
| CR-03 follow-up | The status is Cancelled. Staff choose one of two reasons, the applicant withdrew or did not come. The applicant sees the reason, but not the staff identity. The same applicant may apply again. |
| Q11, CR-04 | Applicant IDs are not case-sensitive. A101 and a101 are the same applicant. |
| Confirmed rules | The catalog shows name, species, description and availability (SR-01). An unavailable animal receives no new applications (SR-02). |

Not answered, so the team's assumption stays in use:

- CR-01: applying again after a rejection. An earlier draft answer proposed a 30-day wait, but the final decisions do not include it. Assumption: allowed, because a rejected application is not active.
- CR-02: the text an applicant sees while the animal is closed.

Limitation: the client role was played by a team member who also worked on the requirements, and AI assistance was used. This session is therefore not outside feedback and does not count as the independent review in section 5.

## 5. Independent requirements review

The reviewer must not have written the requirements. Send the named revision and ask for written findings on validity, consistency, completeness, realism, verifiability, comprehensibility and traceability.

| Date | Reviewer role | Revision | Finding | Decision and rationale | Follow-up |
|---|---|---|---|---|---|
| 2026-12-23 | Friend of Efe, outside the team, no software background | Requirements.md 0.8 | IR-01 Terms such as HTTP 409, JSON and PR, and the test sections, are hard to follow. | Accepted. The terms are explained in the glossary. The test sections stay technical, because developers use them. | Done in 0.9 |
| 2026-12-23 | Same | 0.8 | IR-02 It is odd that an ID in different letter case counts as another person. | Accepted. The client role decided that they are the same applicant. | Done in K-07 (Q11, CR-04) |
| 2026-12-23 | Same | 0.8 | IR-03 It does not feel safe that anyone with the link can see the application. | Not changed. The client role agreed to this on 22 December. The page shows no applicant ID and no staff identity. Kept as a known limitation. | Q7 |
| 2026-12-23 | Same | 0.8 | IR-04 Approval places the animal at once and closes the other applications. If the adopter does not come or withdraws, the animal cannot be made available again. | Accepted as a missing case. The document did not mention it. The client role decided that staff can make the animal available again. | Done in K-18 (Q10, CR-03, SR-14) |
| 2026-12-23 | Same | 0.8 | IR-05 Without notifications, applicants must keep opening the link. | Not changed. Notifications are out of scope. Now stated as an assumption. | Section 2.8 |
| 2026-12-23 | Same | 0.8 | IR-06 Almost everything is marked Draft, which looks unfinished. | Accepted. Requirements covered by a client decision are now Validated. The others stay Draft, because the client role did not discuss them. | Done in 1.0 |
| 2026-12-23 | Same | 0.8 | IR-07 The two agreed changes have not been started. | Accepted. Both were implemented after the review. | Done in K-07 (CR-01) and K-17 (CR-02) |
| 2026-12-23 | Same | 0.8 | IR-08 The document does not say what happens with an unknown application code. | Accepted. | Done: SR-13 in 0.9, test for the receipt page added in K-20 |

The findings came as a written message in Turkish, forwarded by Efe, and are summarized here. The reviewer read the whole document and found it well organized overall.

Limits of this review: the reviewer has no software background and said that the technical and test sections were unfamiliar. The review therefore covers comprehensibility, completeness and realism from a user's view. It does not confirm verifiability or technical consistency. The reviewer read version 0.8 and has not reviewed version 1.3, which adds CR-02 and CR-03.

### 5.1 Reviewer search

| Date | Candidate | Result |
|---|---|---|
| 2026-12-23 | Ayça, team member who did not write the requirements ([PR #36](https://github.com/Erbangurcan/OnlinePetAdoption/pull/36)) | Not available |
| 2026-12-23 | Friend of Efe, outside the team | Review received the same day |

### 5.2 Internal check by the author

Efe's own check of Requirements.md 0.7 on 23 December 2026, with AI assistance. **It is not the independent review**, because Efe wrote the document.

| ID | Finding | Action |
|---|---|---|
| IC-01 | No assumptions section, although the course brief asks for one. | Added in 0.8 (section 2.8) |
| IC-02 | Review and automated checks were team policy but not written as requirements. | Added in 0.8 (DR-01 to DR-03) |
| IC-03 | The project information named an old code revision. | Corrected in 0.8 |
| IC-04 | The Draft status was defined as "not validated with the client", which no longer fits. | Corrected in 0.8 |
| IC-05 | No system requirement states what an unknown application reference returns. | Added in 0.9 as SR-13, also found by the reviewer (IR-08) |

## 6. Links

- K-03 ([#10](https://github.com/Erbangurcan/OnlinePetAdoption/issues/10)): SRS updates after validation.
- K-07 ([#12](https://github.com/Erbangurcan/OnlinePetAdoption/issues/12)): confirmed changes only.
- [Client scenario](ClientScenario.md) and [decision register](RequirementsDecisions.md) from K-01.
