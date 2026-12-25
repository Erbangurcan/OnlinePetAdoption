# K-20 - Final Readiness Audit

- Owner: Erban Gurcan
- Date: 24 December 2026
- Audited baseline: aa707cf
- Work item: K-20, issue #47
- Additional verification commit: 4fc6038
- Status: Pre-release audit

## 1. Scope and Feasibility

The project uses Kanban with four team members. The MVP supports
animal browsing, adoption applications, staff review, placement
management and application history.

The implementation uses C#, ASP.NET Core Razor Pages, .NET 10,
JSON persistence, xUnit, GitHub Actions and Docker.

Automated applicant evaluation, external identity verification,
real payments and physical handover are outside the system scope.

The existing implementation and successful build and test history
demonstrate technical feasibility within the current scope.
Production deployment and multi-instance operation are not claimed.

## 2. Course Assessment Compliance

| Assessment category | Weight | Existing evidence | Remaining action |
|---|---:|---|---|
| Method and process management | 25% | Kanban board, working agreement, WIP limits, KanbanMetrics.md | K-22 and final before-and-after evaluation |
| TDD and testing | 25% | Red-Green-Refactor records, service and web tests, TestCoverage.md | K-23 fault injection, K-24 regression, K-26 evidence consolidation |
| Requirements engineering and modeling | 15% | Requirements.md, Models.md, Architecture.md, ValidationEvidence.md | K-21 final SRS and traceability update |
| Continuous integration | 15% | ci.yml, GitHub Actions history, PipelineReport.md | Verify final release pipeline in K-27 |
| Git collaboration and reviews | 10% | Task-linked branches, commits, pull requests and peer review | K-26 individual contribution evidence and final gate inspection |
| Reproducible delivery and operation | 5% | Dockerfile, DeploymentAndRollback.md, IndependentSetup.md | K-27 versioned release and compatible rollback |
| Product behavior and client acceptance | 5% | Working workflow and simulated client decisions | K-25 final acceptance and usability evaluation |

## 3. Requirements and Submission Checklist

| Course requirement | Evidence at audited baseline | Status or follow-up |
|---|---|---|
| Kanban team of 3-5 students | Four members | Met |
| At least three stakeholder roles | StakeholderAnalysis.md, ClientProfile.md | Documented |
| At least two elicitation techniques | DocumentAnalysis.md, ValidationEvidence.md | Documented |
| Direct stakeholder interaction | Simulated client exchanges on 22 and 23 December | Recorded |
| Independent requirements review | ValidationEvidence.md, section 5 | Recorded; technical limitations acknowledged |
| Minimum six user requirements | Requirements.md: UR-01 to UR-06 | 6 |
| Minimum twelve system requirements | Requirements.md: SR-01 to SR-13 | 13 |
| Minimum four measurable NFRs | Requirements.md: NFR-01 to NFR-04 | 4 |
| Two form-based specifications | Requirements.md: FS-01 and FS-02 | Documented |
| Decision table | Requirements.md, section 9 | Documented |
| Three detailed scenarios | ClientScenario.md, walkthroughs A-C | Update with final rules in K-21 |
| Required UML models | Models.md: use case, class, two sequence diagrams and state diagram | Update with CR-02 and CR-03 in K-21 |
| Architecture and justified decisions | Architecture.md | Review final consistency in K-21 |
| At least two meaningful changes | ChangeAnalysis.md: CR-01 to CR-04 | CR-01 and CR-04 implemented; CR-02 and CR-03 pending at baseline |
| Representative TDD cycles | Commit history, CI results and docs/tdd | Consolidate at least five cycles and one per member in K-26 |
| Integration and acceptance tests | AdoptionWebFlowTests.cs and persistence tests | Final execution in K-24 |
| Core line coverage target of 80% | TestCoverage.md: 98.95% at b320b98 | Repeat measurement on final revision |
| Controlled fault injection | K-23 | Pending |
| CI build, test and readable reports | ci.yml, PipelineReport.md | Final release verification pending |
| Genuine pipeline failure analysis | PipelineReport.md | Documented |
| At least three significant defects or exercises | DefectLog.md, K-22 | Complete final defect evidence |
| Two process improvements | WIP limit adjustment and review checklist | Measure before-and-after outcomes |
| Independent setup | IndependentSetup.md | Source setup passed; Docker package setup was blocked |
| Deployment and recovery | DeploymentAndRollback.md | Rehearse with final data format |
| Versioned release | CI artifacts identified by source SHA | Final release tag and package pending K-27 |
| Instructor access or usable export | Repository, project board and evidence links | Confirm access or export in K-28 |
| Progress and final checkpoint reporting | Versioned project history | Confirm actual reporting dates; do not invent checkpoints |
| Synthetic data | Test fixtures and synthetic application IDs | Recheck before packaging |
| AI assistance records | Existing disclosure sections in project documentation | Consolidate purpose, verification and material corrections |
| Licenses and dependencies | Project configuration and toolchain | Confirm final inventory in K-28 |
| Final report, evidence index and demonstration | K-28 | Pending |

## 4. Risk Register

Likelihood and impact are qualitative assessments as of the audit date,
not measured probabilities.

| Risk | Owner | Likelihood | Impact | Mitigation and observed outcome | Next checkpoint |
|---|---|---|---|---|---|
| R01 - Missing or unclear client decisions | Efe | Low | High | Simulated client sessions and independent review recorded; remaining assumptions documented | K-21, K-25 |
| R02 - Conflicting placements or invalid state transitions | Efe | Medium | High | Concurrent approval tests and authorization checks exist | K-24 |
| R03 - Data loss or incompatible rollback | Anil | Medium | High | Persistent storage, restart tests and compatibility-aware rollback policy | K-27 |
| R04 - Regression after CR-02 and CR-03 | Ayca | Medium | High | Task-specific tests, peer review and CI required before integration | K-24 |
| R05 - Review bottleneck and delayed integration | Erban | Medium | Medium | Current WIP limits are In Progress 4 and Review 2; prioritize reviews | K-22, K-28 |
| R06 - Incomplete requirement traceability | Efe | Medium | High | Existing SRS and test mappings; update final requirements and models | K-21 |
| R07 - Incomplete individual contribution evidence | Ayca | Medium | High | Preserve attributable commits, TDD results and review records | K-26 |
| R08 - Final package or instructor access unavailable | Erban | Medium | High | Verify release links, access permissions and downloadable evidence archive | K-28 |
| R09 - Receipt visibility through shared application link | Erban | Medium | Medium | Client-approved limitation; use synthetic data and avoid exposing staff identity | K-25 |
| R10 - Local Git maintenance interrupted by filesystem locks | Erban | Medium | Medium | Preserve committed work, validate branch status and use a non-destructive temporary maintenance override when needed | Before submission |

## 5. Final Verification Matrix

All results must be recorded against the final tested revision.

| ID | Verification target | Expected outcome | Evidence or owner |
|---|---|---|---|
| T1 | Unauthorized staff decision | Refused; stored records unchanged | Service and web authorization tests |
| T2 | Approve rejected application | Refused; state unchanged | Invalid transition tests |
| T3 | Reject one competing application | Other application remains submitted | Staff review tests |
| T4 | Concurrent approval | Exactly one finalized placement | PlacementServiceTests.cs |
| T5 | Repeated approval or submission after placement | Refused; no duplicate placement | Placement tests |
| T6 | History and restart | Ordered events preserved; staff identity restricted | Web and history tests |
| T7 | Duplicate applicant ID, including letter-case variations | Duplicate refused | DuplicateApplicationTests.cs |
| T8 | Temporary closure and reopening | New applications and approvals blocked while closed; existing cases preserved | K-17 |
| T9 | Placement cancellation and reopening | Animal becomes available; previously closed applications remain closed | K-18 |
| T10 | Applicant ID boundaries | Trimmed length from 1 to 64 accepted; invalid input refused | ApplicantIdValidationTests.cs |
| T11 | Unknown application receipt, SR-13 | HTTP 404, no exposed case details and no stored data change | Receipt_ForUnknownApplication_ReturnsNotFoundWithoutChangingData |
| NFR-01 | Catalog performance | At least 95 of 100 sequential requests within 2 seconds | K-10, repeat in K-24 |
| NFR-02 | Authorization | All unauthorized decisions refused without changing data | K-24 |
| NFR-03 | Reliability | All saved records unchanged after ten controlled restarts | K-15, repeat in K-24 |
| NFR-04 | Data integrity | One successful approval in each of 100 concurrent trials | K-24 |
| V01 | Core line coverage | At least 80% | K-24 |
| V02 | Controlled fault detection | Relevant test detects fault; restored implementation passes | K-23 |
| V03 | Client acceptance and usability | Record actual participant results and limitations | K-25 |
| V04 | Release and rollback | Versioned package starts, responds to health check and supports documented recovery | K-27 |

## 6. Baseline Verification

At revision aa707cf on 24 December 2026:

- 51 automated .NET tests passed.
- 0 tests failed.
- 0 tests were skipped.
- One build warning was reported.
- The previous coverage measurement is historical and must not be
  presented as coverage of the final release.

A missing SR-13 test was identified in the SRS and confirmed by
inspection of the existing test suite.

Commit 4fc6038 adds the missing unknown-receipt test. The behavior
already existed, so this is a verification improvement, not a new
Red-Green-Refactor implementation cycle.

The revised test suite and peer review must pass before integration.

## 7. Checkpoint and Release Readiness

- Initial planning and setup: documented in the kickoff and repository history.
- First tested increment: documented through feature commits and CI.
- Requirements changes: decisions and implementation evidence recorded.
- Current checkpoint, 24 December: baseline audited and gaps identified.
- Final checkpoint: pending completion of the remaining Kanban cards.

The original short execution forecast was extended. The course allows
a maximum six-week project window. Actual activity dates and limitations
must be retained; no earlier checkpoint completion is assumed.

## 8. AI Assistance

AI assisted with checking requirements against the course rubric,
identifying the missing SR-13 test and drafting this audit and risk
register. The developer reviewed the proposed test and ran the tests
locally. Final claims must be checked against versioned evidence.

## 9. Conclusion

The project has a working and tested baseline. Final submission is
not yet approved by this audit. Remaining acceptance, verification,
process evaluation and release activities must be completed and linked
before declaring the product release-ready.

## Evidence Links

- Repository: https://github.com/Erbangurcan/OnlinePetAdoption
- Kanban: https://github.com/users/Erbangurcan/projects/1
- CI: https://github.com/Erbangurcan/OnlinePetAdoption/actions
- K-20: https://github.com/Erbangurcan/OnlinePetAdoption/issues/47
- [Requirements](Requirements.md)
- [Models](Models.md)
- [Architecture](Architecture.md)
- [Validation evidence](ValidationEvidence.md)
- [Change analysis](ChangeAnalysis.md)
- [Test coverage](TestCoverage.md)
- [Pipeline report](PipelineReport.md)
- [Kanban metrics](KanbanMetrics.md)
- [Defect log](DefectLog.md)
- [Deployment and rollback](DeploymentAndRollback.md)
