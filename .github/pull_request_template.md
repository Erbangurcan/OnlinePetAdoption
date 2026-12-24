## Card

Closes #<!-- issue number --> (K-<!-- id -->)

## Summary

<!-- What changes and why. -->

## Evidence

- CI run: <!-- link -->
- Tests: <!-- new or changed tests, or why none -->

## Review checklist

Each item comes from a defect in [DefectLog.md](https://github.com/Erbangurcan/OnlinePetAdoption/blob/main/docs/DefectLog.md). Tick it, or write why it does not apply.

- [ ] **Every page that shows a new or changed status or field has a web-level check** (receipt and staff page). DEF-01
- [ ] **Boundary tests include the limit with surrounding spaces or other normalized input**, and validation uses the same value that is stored. DEF-02
- [ ] **A pipeline change and the files it uses are in this PR**, and this PR's CI run passed. DEF-03
- [ ] **Documents affected by this change are updated** (README, Requirements, Models, runbooks), or none are affected. DEF-04
- [ ] **Figures and claims in documents are derived from the source data**, and the reviewer checked at least one against it. DEF-05

## Reviewer

- [ ] I checked the items above, not only the diff.
