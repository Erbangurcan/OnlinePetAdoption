# K-24 - Final Verification Report

## 1. Measurement Environment

- Date: 26 December 2026
- Author: Erban Gurcan
- Tested source revision: aceaf98
- Operating system: Windows
- .NET SDK: 10.0.300
- Python: 3.12.10
- Configuration: Release
- Test framework: xUnit
- Coverage tool: Coverlet
- Test data: Synthetic

## 2. Regression Test Results

| Result | Count |
|---|---:|
| Total | 86 |
| Passed | 86 |
| Failed | 0 |
| Skipped | 0 |

All 86 automated tests passed.

Evidence: [Regression results](evidence/K24-regression.md)

## 3. Coverage Results

| Scope | Coverage |
|---|---:|
| Overall line coverage | 98.47% (388/394) |
| Core business logic | 99.57% (233/234) |
| Overall branch coverage | 92.17% |
| Core line coverage target | 80% |

The core scope includes the OnlinePetAdoption.Web.Adoptions
namespace and excludes Razor Pages and application startup.

The coverage target is satisfied.

Evidence: [Coverage report](evidence/K24-coverage.cobertura.xml)

## 4. Non-Functional Requirements

| Requirement | Target | Actual result | Outcome |
|---|---|---|---|
| NFR-01 Performance | At least 95/100 requests within 2 seconds | 100/100 | Pass |
| NFR-02 Authorization | Unauthorized decisions refused without mutation | Authorization tests passed | Pass |
| NFR-03 Reliability | Data unchanged after 10 controlled restarts | Restart integration test passed | Pass |
| NFR-04 Data integrity | Exactly one successful approval in 100 repeated concurrent runs | Concurrency test passed | Pass |

The targeted NFR suite completed with 10 passed,
0 failed and 0 skipped tests.

Evidence: [NFR results](evidence/K24-nfr.md)

### Catalog Performance

100 sequential requests were executed against a local
Kestrel instance using isolated synthetic data.

| Metric | Milliseconds |
|---|---:|
| Minimum | 0.89 |
| Median | 1.29 |
| 95th percentile | 16.45 |
| Maximum | 130.20 |

Evidence: [Raw measurements](evidence/K24-catalog-performance.csv)

## 5. Integration and Acceptance Scenario Coverage

| Scenario | Automated verification | Result |
|---|---|---|
| A - Available animal application and receipt after restart | SubmitAvailableApplication_CanReadSubmittedReceiptAfterRestart | Pass |
| B - Unavailable animal application | SubmitUnavailableApplication_RejectsWithoutSaving | Pass |
| C - Competing staff approvals | ConcurrentApprovals_ForTheSameAnimal_CreateExactlyOnePlacement | Pass |
| D - Temporary animal closure and reopening | ClosedAnimal_KeepsApplicationsAndRefusesApprovalUntilReopenedAcrossRestarts | Pass |
| E - Placement cancellation | CancelledPlacement_ReopensTheAnimalAndKeepsClosedApplicationsClosedAcrossRestarts | Pass |

These results provide automated scenario verification.
Final participant acceptance and usability evaluation
are recorded separately under K-25.

## 6. Limitations

- Two xUnit1031 analyzer warnings were reported.
- The integration test host reported static file warnings.
- Performance was measured locally, not under production load.
- High coverage does not guarantee the absence of defects.
- Results apply to the tested revision. If executable code
  changes before release, regression testing must be repeated.

## 7. Conclusion

The tested source revision satisfies the measured regression,
coverage and non-functional requirements targets.

Peer review and CI verification are required before closing K-24.
