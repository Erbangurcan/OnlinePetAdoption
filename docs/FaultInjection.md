# K-23 - Controlled Fault Injection

- Card: [K-23, issue #51](https://github.com/Erbangurcan/OnlinePetAdoption/issues/51). Owner: Anıl Güler
- Run on: 25 December 2026, Windows, .NET SDK 10.0.405
- Baseline revision: [`aa707cf`](https://github.com/Erbangurcan/OnlinePetAdoption/commit/aa707cf55527a56cc743c56f35366fa240f4811a) on `main` (merge of PR #58). Its main CI run [51620888258](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/51620888258) passed.

> **This is a controlled exercise, not a real defect.** The fault was applied in a separate, temporary worktree of `aa707cf`, never committed and never pushed. No branch, `main` included, ever contained it. This pull request adds documentation and evidence files only.

## 1. Rule and tests

**Rule: SR-07.** The system shall refuse approval or rejection by a user without staff authority before disclosing case details, and shall leave the application unchanged.

This is a critical rule because an approval by a non-staff user would finalize a placement (SR-09) and close competing applications. The rule is enforced in `AdoptionApplicationService.Decide`, which both `Approve` and `Reject` call:

```csharp
if (!reviewer.IsStaff)
{
    throw new UnauthorizedAccessException("Only authorized staff may review applications.");
}
```

**Targeted tests:** `StaffReviewServiceTests`, 8 tests. The SR-07 verification methods among them are:
- `Approve_ByNonStaff_IsRefusedAndLeavesApplicationSubmitted`
- `Reject_ByNonStaff_IsRefusedAndLeavesApplicationSubmitted`
- `Approve_ForUnknownApplication_ChecksAuthorityBeforeExistence`

## 2. The fault

A realistic slip: while editing the shared `Decide` method, the authority check ends up covering rejections only. One line in [`K23-fault.patch`](evidence/K23-fault.patch):

```diff
-        if (!reviewer.IsStaff)
+        if (!reviewer.IsStaff && decision == ApplicationStatus.Rejected)
```

**Expected effect:**
- A non-staff user can approve an application.
- An unknown application reports "does not exist" to a non-staff user, which discloses case information.
- Rejection by a non-staff user is still refused, so the rejection test should still pass.

## 3. Results

| Step | Targeted (`StaffReviewServiceTests`) | Full suite | Output |
|---|---|---|---|
| 1. Baseline `aa707cf` | 8 passed | 51 passed | [targeted](evidence/K23-baseline-targeted.txt), [full](evidence/K23-baseline-full.txt) |
| 2. Fault applied | **4 failed**, 4 passed | **4 failed**, 47 passed | [targeted](evidence/K23-fault-targeted.txt), [full](evidence/K23-fault-full.txt) |
| 3. Restored (`git status` clean) | 8 passed | 51 passed | [targeted](evidence/K23-restored-targeted.txt), [full](evidence/K23-restored-full.txt) |

Every test command exited 1 with the fault applied and 0 in the baseline and restored runs.

**The four failures and why each is the expected reason:**

| Test | Failure | Meaning |
|---|---|---|
| `Approve_ByNonStaff_IsRefusedAndLeavesApplicationSubmitted` | No exception was thrown | A non-staff user approved the application |
| `Approve_ForUnknownApplication_ChecksAuthorityBeforeExistence` | Expected `UnauthorizedAccessException`, actual `KeyNotFoundException` | Existence was revealed before authority was checked |
| `Decision_ByStaff_AddsOneHistoryEntryWithTheReviewer(Approved)` | Expected `UnauthorizedAccessException`, actual `InvalidOperationException` | A non-staff approval reached the status check |
| `Decision_ByStaff_AddsOneHistoryEntryWithTheReviewer(Rejected)` | Same as above | Same as above |

`Reject_ByNonStaff_IsRefusedAndLeavesApplicationSubmitted` kept passing, as expected. The tests detect the fault precisely: they fail only on the decision that lost its check.

## 4. Observation: the web tests did not fail

The 4 failures were all service tests. `AdoptionWebFlowTests.Decision_ByApplicant_IsRefusedWithoutDisclosingTheCase` still passed. In the web app the `/Staff` folder requires the staff role (`AuthorizeFolder` in `Program.cs`), so a user who is not signed in as staff is redirected to `/staff/signin` before the service is called.

The service check is therefore a second line of defence. Without the service tests, this fault would have stayed hidden until another caller (for example a future API) used the service directly. This exercise shows the service tests are the ones that protect this line.

## 5. Prevention

How this fault would be stopped before it reached `main`:
1. **Tests:** the four SR-07 service tests fail, and the test step exits 1.
2. **CI:** `verify` is a required check on `main`. A failed test step stops packaging and test deployment ([PipelineReport section 3](PipelineReport.md)), and the K-19 report lists the failed tests in the job summary.
3. **Review:** one approving review is required on `main` ([PipelineReport section 4](PipelineReport.md)). A change to the authority check in `Decide` is visible in the diff.

The fault was not pushed, so the CI step above is based on the pipeline's existing behaviour, not on a run with this fault.

## 6. How to repeat

The patch file is not part of `aa707cf`, because it was added by this report. Check out [`c169d49`](https://github.com/Erbangurcan/OnlinePetAdoption/commit/c169d49076054f694fe497dd4d981bf9db6218ee) instead: it is `aa707cf` plus this report's documentation files, with identical code (`git diff --stat aa707cf c169d49 -- src tests` prints nothing).

```text
git switch --detach c169d49
dotnet test tests/OnlinePetAdoption.Tests/OnlinePetAdoption.Tests.csproj --configuration Release
git apply docs/evidence/K23-fault.patch
dotnet test tests/OnlinePetAdoption.Tests/OnlinePetAdoption.Tests.csproj --configuration Release
git checkout -- src/OnlinePetAdoption.Web/AdoptionApplicationService.cs
dotnet test tests/OnlinePetAdoption.Tests/OnlinePetAdoption.Tests.csproj --configuration Release
```

Add `--filter "FullyQualifiedName~StaffReviewServiceTests"` for the targeted runs. The output files have absolute paths removed and blank lines dropped, otherwise they are unchanged.

## 7. AI assistance

Claude (Claude Code) was used to choose the rule, write the fault patch, run the three steps and write this report. The pull request reviewer checks the evidence.
