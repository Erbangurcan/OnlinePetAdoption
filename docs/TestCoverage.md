\# K-14 - Test Coverage Report



\## 1. Measurement Information



\- Date: 22 December 2026

\- Author: Erban Gurcan

\- Baseline commit: b320b98

\- Framework: .NET 10 and xUnit

\- Coverage tool: Coverlet

\- Target: At least 80% line coverage for core business logic



\## 2. Test Execution



The following command was executed from the repository root:



```powershell

dotnet test tests/OnlinePetAdoption.Tests/OnlinePetAdoption.Tests.csproj --collect:"XPlat Code Coverage" --results-directory TestResults/K14

```



| Result | Count |

|---|---:|

| Total tests | 32 |

| Passed | 32 |

| Failed | 0 |

| Skipped | 0 |



\## 3. Coverage Results



| Scope | Line Coverage |

|---|---:|

| Overall application | 93.75% (345/368) |

| Core business logic | 98.95% (188/190) |

| AdoptionApplicationService | 98.75% (158/160) |

| ShelterCatalog | 100% |

| StaffAccounts | 100% |



Overall branch coverage: 85.91%.



The core business logic measurement includes the types in the

OnlinePetAdoption.Web.Adoptions namespace. Razor Pages and application

startup are included in overall application coverage but excluded

from the core business logic measurement.



\## 4. Findings and Limitations



\- All 32 automated tests passed.

\- Core business logic coverage exceeded the 80% target.

\- Lines 133-134 of AdoptionApplicationService.cs were not covered.

&#x20; These lines contain a defensive check against an existing placement.

\- UI and startup components have some uncovered paths.

\- An xUnit1031 warning was reported in PlacementServiceTests.cs.

\- Static file warnings were reported by the integration test host.

\- Coverage alone does not guarantee the absence of defects.



\## 5. Conclusion



The measured core business logic coverage is 98.95%.

The 80% line coverage target is satisfied. No additional tests

are required solely to meet the coverage threshold.



Peer review and CI verification are required before closing K-14.

