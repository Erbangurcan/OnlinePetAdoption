# K-25 | Final acceptance and usability

- Card: [K-25, issue #53](https://github.com/Erbangurcan/OnlinePetAdoption/issues/53). Owner: Efe Şamil Sarıgül
- Criteria: walkthroughs A to E in [ClientScenario.md](ClientScenario.md) and the acceptance tests in [Requirements.md](Requirements.md), section 11
- Status: **In progress.** The acceptance scenarios passed. Feedback on a demonstration of the site is recorded. The client role decided the findings. The hands-on session and the acceptance decision are still open.

| Part | Status |
|---|---|
| 1. Acceptance scenarios | Done, 25 of 25 steps passed |
| 2.1 Feedback on a demonstration | Done, 25 December 2026 |
| 2.2 Hands-on session | Pending |
| 3. Findings | Done, 10 recorded and decided by the client role on 26 December 2026 |
| 4. Acceptance decision | Pending |

## 1. Acceptance scenarios

- Date: 25 December 2026
- Source revision: `main` at `aceaf98`, Release build
- Data: synthetic applicant IDs and two demo staff accounts. Scenarios A, B and D started with an empty data folder. C continued after B, and E continued after D.
- Method: a script sent the requests to the running application and read the pages and the stored data. "Restart" means that the process was stopped and started again. No person took part, so this section says nothing about usability.

### A. Submit and return

Requirements: SR-02 to SR-05, SR-13, T7, T10, T11

| Step | Expected | Actual | Status |
|---|---|---|---|
| Submit A-101 for Milo | Redirect to a receipt, one application stored | HTTP 302, 1 stored | Pass |
| Restart, reopen the receipt | Milo, Submitted. Milo still available | Receipt: Submitted. Catalog: Available | Pass |
| Submit a blank ID | Message, nothing stored | "Enter an applicant ID.", 1 stored | Pass |
| Submit an ID of 65 characters | Message, nothing stored | "Use at most 64 characters.", 1 stored | Pass |
| Submit an ID of 64 characters with spaces around it | Accepted | HTTP 302, 2 stored | Pass |
| Submit a-101 for Milo again | Refused as a duplicate, letter case ignored | HTTP 409, 2 stored | Pass |
| Open an unknown reference | 404 | HTTP 404 | Pass |

### B. An unavailable animal

Requirements: SR-01, SR-02

| Step | Expected | Actual | Status |
|---|---|---|---|
| Look for an application link for Luna | Unavailable, no link | Unavailable, link: no | Pass |
| Submit directly for Luna | 409, nothing stored | HTTP 409, 0 stored | Pass |
| Submit directly for an unknown animal | 404, nothing stored | HTTP 404, 0 stored | Pass |

### C. Competing staff decisions

Requirements: SR-06 to SR-12, T1 to T5

| Step | Expected | Actual | Status |
|---|---|---|---|
| Approve A without signing in | Sent to sign-in, both stay Submitted | HTTP 302 to sign-in, both Submitted: yes | Pass |
| Sign in with a wrong access code | Refused | HTTP 200, still on sign-in | Pass |
| Two staff members approve A and B at the same time | One succeeds, the other is refused. Hazel Adopted | HTTP 302 and 409. Stored: Approved, Closed. Hazel: Adopted | Pass |
| Repeat the losing approval | 409, no second placement | HTTP 409 | Pass |
| Open the closed receipt | Closed with the reason, no staff ID | Closed, "Closed because this animal was adopted.", staff ID shown: no | Pass |
| Reject one of two applications for Milo | Only this one changes, Milo stays available | Rejected and Submitted. Milo: Available | Pass |

### D. Temporary closure

Requirements: SR-15, T8

| Step | Expected | Actual | Status |
|---|---|---|---|
| Close Milo to applications | Catalog shows Temporarily closed, no link | HTTP 302. Temporarily closed, link: no | Pass |
| Submit a third application | 409, nothing stored | HTTP 409, 2 stored | Pass |
| Restart, then approve A | 409, A and B stay Submitted | HTTP 409. Submitted, Submitted | Pass |
| Reopen Milo and approve A | A Approved, B Closed | HTTP 302 and 302. Approved, Closed | Pass |

### E. Cancelled placement

Requirements: SR-12, SR-14, T9

| Step | Expected | Actual | Status |
|---|---|---|---|
| Cancel the placement without a reason | 400, nothing changes | HTTP 400, Approved | Pass |
| Cancel it with the reason "The applicant did not come" | A Cancelled, B stays Closed, Milo Available | HTTP 302. Cancelled, Closed. Milo: Available | Pass |
| Open the receipt of A | Cancelled with the reason, no staff ID | Cancelled, reason shown: yes, staff ID shown: no | Pass |
| Cancel it again | 409, nothing changes | HTTP 409, Cancelled | Pass |
| Restart. The same applicant applies again and is approved | New application accepted and Approved, Milo Adopted | HTTP 302 and 302. Approved. Milo: Adopted | Pass |

## 2. Participant feedback

### 2.1 Feedback on a demonstration

| Item | Record |
|---|---|
| Date | 25 December 2026 |
| Participant | Friend of Efe |
| Format | Watched a recorded 3-minute demonstration of the site, then sent a written comment in Turkish through Efe |
| Shown | `main` at `aceaf98` with synthetic data and Turkish captions: catalog, application, duplicate, staff sign-in, approval, cancellation, temporary closure, rejection, restart and sign-out |
| Result | Findings AF-01 to AF-10 in section 3 |

Overall, the participant found the site simple and clear and the rules well built for a course project, but not ready for a real shelter.

### 2.2 Hands-on session

**Pending.** This section is filled in only after a real session.

Give the participant the task, not the solution. Do not help unless the participant is stuck, and write that down. Use synthetic applicant IDs only.

| ID | Role | Task | What to observe |
|---|---|---|---|
| U1 | Applicant | Find an animal that you can adopt and apply for it. | Finds the form without help |
| U2 | Applicant | Close the page. Later, find out what happened to your application. | Notices that the page address must be kept |
| U3 | Applicant | Try to apply for Luna. | Understands why it is not possible |
| U4 | Staff | Sign in and approve one of two applications for the same animal. | Expects that the other one is closed |
| U5 | Staff | An animal is ill. Stop new applications for a while, then allow them again. | Finds the close and reopen buttons |
| U6 | Staff | The adopter did not come. Make the animal available again. | Finds the cancellation and chooses the right reason |

Record for each task: done without help, done with help, or not done, and what the participant said.

| Date | Participant and role | Format | Task | Result | Observation |
|---|---|---|---|---|---|
| Pending | | | U1 to U6 | | |

Questions after the tasks:

1. Which text or button was unclear?
2. Did the application receipt tell you what you needed to know?
3. What would stop you from using this site?

## 3. Findings

| ID | Finding | Requirement | Decision (fix, defer or no change) | Link |
|---|---|---|---|---|
| AF-01 | The purpose of the site, how to apply and the animal states are clear. | UR-01, UR-02, SR-01 | No change | Section 2.1 |
| AF-02 | The difference between Unavailable and Temporarily closed needs a short explanation. | SR-01, SR-15 | Defer | Section 2.1 |
| AF-03 | Seeing the result, the history and the reason for a closed or cancelled application is good, but a rejected application shows no reason. | UR-03, SR-12 | Defer. A rejection reason is not required for this release. The reasons for closed and cancelled applications stay | Section 2.1 |
| AF-04 | Keeping the page link is inconvenient. A search by application number or a notification would be easier. | UR-03 | Defer, notifications are out of scope (IR-05) | [Review](ValidationEvidence.md) |
| AF-05 | The staff page is tidy with a few applications. With dozens it needs a filter, a search or groups by status. | UR-04, UR-06 | Defer, the demo data is small | Section 2.1 |
| AF-06 | The long reference codes and the UTC times are tiring to read. | SR-04, SR-12 | Defer | Section 2.1 |
| AF-07 | Closing the other applications at approval is too early. After the cancellation, B-102 stayed closed. They could wait until the handover. | SR-09, SR-11, BR-07 | No change. Approval closes the other pending applications at once, and they stay closed after a cancellation. Applicants may apply again when the animal is available. This confirms Q5, Q6 and Q10 | [Decisions](ValidationEvidence.md) |
| AF-08 | Cancelling a placement, and closing an animal without deleting its applications, make sense. | UR-05, UR-07 | No change | Section 2.1 |
| AF-09 | Staff should be able to add a reason when they close an animal. | SR-15 | Defer, listed in Requirements.md section 13.1 | [Requirements](Requirements.md) |
| AF-10 | A real shelter also needs photos, age and health of the animals, and contact details and basic questions for applicants. | SR-01, SR-03 | Defer, the project uses synthetic data and one applicant ID only | Section 2.1 |

Efe proposed the decisions. Erban Gürcan confirmed them in the simulated client role on 26 December 2026 and decided AF-03 and AF-07 ([comment on #66](https://github.com/Erbangurcan/OnlinePetAdoption/pull/66#issuecomment-8076967699)). Deferred findings are possible future improvements and do not block the release.

Known limits before the session: anyone with the link can open a receipt (Q7), and there are no notifications. Both are listed in the requirements.

## 4. Acceptance decision

**Pending.** The client role decided the findings in section 3, and gives the final acceptance decision after the hands-on session is completed and recorded.

| Date | Role and name | Decision | Conditions |
|---|---|---|---|
| Pending | | | |
