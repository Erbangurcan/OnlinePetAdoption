# Online Pet Adoption Site
## Draft project proposal and Kanban kickoff

**Status** Draft for team, client and instructor review  
**Team** Erban Gürcan, Efe Şamil Sarıgül, Anıl Güler, and Ayça Keskin  
**Primary method** Kanban  
**Course topic** Topic 16 in Software Engineering Semester Project 2026 Fall

### Client, problem and value

The client will be simulated. The operating context is a small animal shelter, and the role-player will act as its adoption coordinator. The team's client liaison will record the role-player's name and agreement and schedule an independent requirements review. The feedback log will identify role-play as such.

The proposal assumes the shelter needs a shared view of animal availability, submitted applications and the outcome of human review. The intended outcome is an auditable record of each decision and at most one finalized placement per animal. Validate the assumed problem and expected value with the client.

| Stakeholder | Goal and decision authority |
|---|---|
| Adoption applicant | Submit an application and understand its status. May request clarification about their own application. |
| Shelter adoption coordinator and staff | Maintain animal records and deal with competing applications. The designated coordinator clarifies shelter policy and approves proposed requirements changes with the team. Authorized staff record review decisions. |
| Foster caregiver | Needs predictable handoff information and is affected by placement decisions. Can give feedback on handoff needs without requiring a system account. |

A candidate conflict is timely answers for applicants versus enough time for staff to review competing applications fairly. Confirm who can see application history, which role can finalize a placement and which information the caregiver needs.

### MVP and feasibility

The proposal covers one shelter with two user-facing roles, a web interface, application rules and persistent synthetic data. The five core capabilities are animal records and browsing, application submission, staff review, placement finalization and application history. A possible first increment is browsing one available animal, submitting an application and having authorized staff record a decision.

Defer automated applicant judgments, external identity verification and real payments. A human performs adopter assessment and the physical handoff. Confirm the boundary and any handoff status with the client.

**Candidate stack** C# with ASP.NET Core Razor Pages, SQLite and xUnit, with GitHub for the shared repository and reviews, GitHub Actions for CI, GitHub Projects or the team's existing board, and Docker for delivery to a test environment. Confirm repository access, a repeatable package restore and a machine that can build and run the container. The kickoff environment has .NET 10, and an ASP.NET Core Razor Pages template built successfully. The xUnit restore probe could not resolve the NuGet host (NU1301). Verify package restore on the shared CI runner or an authorized team machine before starting the first documented Red run. Version the SRS and decisions alongside the code or link their version history from the evidence index.

### Three candidate requirements

These initial candidates arise from the assignment and need client validation before becoming a baseline.

| ID | Level and nature | Proposed statement | Verification |
|---|---|---|---|
| UR-01 | User, functional | The applicant shall be able to submit an adoption application for a listed animal that is open for applications. | Acceptance scenario starting on the animal's listing |
| SR-01 | System, functional | The system shall accept application approval or rejection only from authorized shelter staff. | Verify that an unauthorized request is refused and the stored status stays unchanged |
| SR-02 | System, functional | The system shall allow at most one finalized placement per animal, including when placement requests overlap in time. | Unit rule test and an integration test that asserts the persisted outcome of competing requests |

**Preliminary scenario.** An animal is listed and two submitted applications are eligible for placement under the eventual agreed policy. Two authorized staff members attempt to finalize different placements for that animal. One attempt succeeds. The other reports a conflict. The stored data contain exactly one finalized placement and the corresponding finalization event. The post-conflict status of the losing application requires a client decision.

**First testable rule.** Given an animal with an existing finalized placement, when a second valid application is submitted for finalization by authorized staff, the operation shall refuse the request and preserve the existing finalized placement. A separate integration test must exercise simultaneous attempts against shared storage.

### Elicitation and independent validation

Use a short client interview and an independent review of a brief prototype or concrete scenarios. Record the date, participants, findings, open questions, decisions and resulting requirement IDs. Seek regular follow-up when the client is available. Use the instructor, another team or an agreed independent role-player for at least one requirements review.

Interview prompts:

1. Which staff members may review applications and who may finalize a placement?
2. What must happen between approval and finalization?
3. May several applications for the same animal remain open? What happens to them when a placement is finalized?
4. Who may view each part of an application's history?
5. From a caregiver's perspective, what information signals that a handoff can proceed?

The guide suggests an additional review criterion or approval step as a possible change challenge. Record any actual request, approval, baseline impact and implementation as they occur.

### Initial risks

| Risk | Proposed owner | Likelihood | Impact | Mitigation |
|---|---|---|---|---|
| Client or independent reviewer unavailable in the two-day work window | Client liaison, name pending | High | High | Arrange a named reviewer early. Record open questions as assumptions until reviewed. |
| Approval and finalization rules are ambiguous | Requirements owner, name pending | High | High | Resolve the distinction with the client and capture alternatives in the decision table. |
| Competing writes produce inconsistent placement or history | Technical owner, name pending | Medium | High | Design the persistence constraint and use a concurrent integration check. |
| CI, package restore or container deployment delays delivery | Delivery owner, name pending | Medium | High | Validate restore, a small CI run and the test environment before adding features. |
| Two days leave a short window for observed improvements and course checkpoints | Team coordinator, name pending | High | High | Record real events at the time. Confirm the course reporting schedule with the instructor. |

### Proposed Kanban working agreement

Kanban fits the project because small requirements, tests and reviewed changes can move independently through a single workflow, and review queues can be measured as they form. The team should adopt or adjust these initial policies openly.

| State | Entry or operating policy |
|---|---|
| Backlog | Capture work with an ID, expected outcome and source. Keep it ordered. |
| Ready | A reviewer can understand the outcome, acceptance criteria and known dependencies. |
| In Progress | Pull the highest-priority ready item when capacity opens. Initial WIP limit is 2. Start TDD here when the item adds or changes a core rule. |
| Review | Link the change and test evidence. Initial WIP limit is 1. The change is still in progress overall and its age continues to increase. |
| Done | Acceptance criteria and tests pass, peer review and CI succeed, documentation is current and critical defects are resolved. Record the completion timestamp. |

A card represents one reviewable outcome. A blocked card stays in its current column and counts toward its limit. Record the reason, owner and blocked timestamp, and prioritize unblocking work. Discuss limit breaches and record what led to them. Measure cycle time from first entry into In Progress to Done in elapsed hours. Measure WIP across In Progress and Review, throughput as items entering Done per day, and age from the same start timestamp to the time of observation for open items. Preserve transitions and review comments. Record an observed bottleneck and two process changes with before-and-after evidence.

### Starter backlog

| ID | Card title | Acceptance criterion |
|---|---|---|
| K-01 | Confirm client, team and independent review | Record the actual client arrangement, stakeholder roles, interview and independent review plan. |
| K-02 | Establish the shared repository, board and CI | Team members can access shared work. A reviewed baseline change produces a linked build/test run. |
| K-03 | Validate the first requirements baseline | Record feedback and decisions, update candidate requirements and link the approved scope and rules. |
| K-04 | List animals and submit an application | A synthetic applicant can submit for an eligible animal, and the new application can be retrieved. |
| K-05 | Record an authorized review decision | Authorized staff may approve or reject under the agreed policy. Unauthorized requests are refused without updating state. |
| K-06 | Finalize a single placement and show application history | A successful placement and its history are stored. A conflicting or invalid finalization preserves the stored outcome. |
| K-07 | Apply a reviewed change and run regression checks | Link the approved change, affected baseline rule, revised criterion, tests, implementation and passing results. |
| K-08 | Prepare the release and evidence index | Identify the release revision and link test, CI, setup, recovery, review, client and process evidence. |

### Two-day execution window

**Day 1.** Confirm the team, client and review arrangements. Set up the shared board, repository and basic CI. Interview the client or role-player and review the first requirements baseline. Build a small vertical slice from listing to persisted application, recording Red and Green revisions, reviews and board transitions as they occur.

**Day 2.** Finish staff review, placement finalization and history. Run the integration, acceptance and measurable NFR checks. Implement an approved change to a working rule and show regression results. Attempt the independent setup, test deployment and recovery. Link the release and evidence, then rehearse the demo and individual defense. Track the second meaningful change, defect analysis and observed process improvements using their real dates and outcomes.

The assignment specifies course checkpoints and reports at the end of project weeks 3 and 6. The two-day work window is the team's delivery target. Confirm how the team should report its progress at the course checkpoints.

### Evidence and AI assistance

Use requirement IDs, Kanban card IDs, pull-request links, test names, CI runs and release tags to connect decisions to outcomes. Each student should contribute to requirements, testing, implementation and review, and have at least one attributable TDD cycle.

AI helped draft this proposal, candidate requirements and working agreement from the assignment. Team and client validation are pending. Record which suggestions the team adopts, how it checks them and what it materially corrects.



### Kanban policy change record — 22 December 2026

The board currently uses **In Progress: 4** and **Review: 2**, replacing the initial limits of 2 and 1 above. The exact effective times of the earlier limit changes were not recorded; this entry documents the observed current policy, not a retrospective date of adoption.

Rationale: four team members can work on independent tasks concurrently without unnecessary waiting for a development slot. Keeping Review limited to two cards constrains the peer-review queue. Each member should have at most one active development task; finish or unblock existing work before pulling more. Blocked cards still count toward the limit, and reviews take priority when the Review column is full.

Evidence: [Kanban board](https://github.com/users/Erbangurcan/projects/1/views/1), observed on 22 December: In Progress 3/4, Review 1/2, Done 11. Track elapsed cycle time, card age, daily throughput, and review queue size in subsequent snapshots, and compare with earlier measurements in [K-12](https://github.com/Erbangurcan/OnlinePetAdoption/issues/24). No improvement is claimed until measured.
