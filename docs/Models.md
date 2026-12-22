# System Models

- Work item: K-03
- Version: 0.3 (Draft)
- Related: [Requirements](Requirements.md), [Architecture](Architecture.md)
- Code baseline: `main` at `2ac1e38`

K-06A (SR-09, SR-10, SR-11) is implemented. A placement is the single Approved application of an animal, so `Placement` is a logical link rather than a stored record.

## 1. Use Case Diagram

```mermaid
flowchart LR
    applicant(["Applicant"])
    staff(["Shelter staff"])
    coordinator(["Adoption Coordinator"])

    subgraph system["Online Pet Adoption Site"]
        uc1(["Browse animals"])
        uc2(["Submit application"])
        uc3(["Check application status"])
        uc4(["Sign in as staff"])
        uc5(["Review applications"])
        uc6(["Approve and place"])
        uc7(["Reject application"])
        uc8(["View application history"])
    end

    applicant --- uc1
    applicant --- uc2
    applicant --- uc3
    staff --- uc4
    staff --- uc5
    staff --- uc8
    uc5 -. includes .-> uc6
    uc5 -. includes .-> uc7
    uc6 -. requires .-> uc4
    uc7 -. requires .-> uc4
    coordinator --- uc8
```

| Use case | Requirements |
|---|---|
| Browse animals | UR-01, SR-01 |
| Submit application | UR-02, SR-02, SR-03, SR-04 |
| Check application status | UR-03, SR-12 |
| Sign in as staff | SR-06 |
| Approve and place | UR-05, SR-08, SR-09, SR-10, SR-11 |
| Reject application | UR-04, SR-07, SR-08 |
| View application history | UR-06, SR-12 |

## 2. Class Diagram

```mermaid
classDiagram
    class ShelterAnimal {
        +int Id
        +string Name
        +string Species
        +string Description
        +bool IsAvailable
    }
    class AdoptionApplication {
        +Guid Id
        +int AnimalId
        +string ApplicantId
        +ApplicationStatus Status
        +List~ApplicationHistoryEntry~ History
    }
    class ApplicationHistoryEntry {
        +ApplicationStatus Status
        +DateTimeOffset Timestamp
        +string ReviewerId
        +string Reason
    }
    class ApplicationStatus {
        <<enumeration>>
        Submitted
        Approved
        Rejected
        Closed
    }
    class Placement {
        <<logical>>
        +int AnimalId
        +Guid ApplicationId
        +DateTimeOffset FinalizedAt
    }
    class Reviewer {
        +string Id
        +bool IsStaff
    }
    class AdoptionApplicationService {
        +Submit(animal, applicantId) AdoptionApplication
        +Approve(id, reviewer) AdoptionApplication
        +Reject(id, reviewer) AdoptionApplication
        +Find(id) AdoptionApplication
    }
    class StaffAccounts {
        +IsValid(staffId, accessCode) bool
    }

    ShelterAnimal "1" --> "0..*" AdoptionApplication : receives
    AdoptionApplication "1" *-- "1..*" ApplicationHistoryEntry : history
    AdoptionApplication --> ApplicationStatus
    ShelterAnimal "1" --> "0..1" Placement : placed by
    Placement "1" --> "1" AdoptionApplication : approved case
    AdoptionApplicationService --> AdoptionApplication : stores (JSON)
    AdoptionApplicationService ..> Reviewer : checks authority
    StaffAccounts ..> Reviewer : signs in
```

## 3. Sequence Diagram: Submit and Approve (normal flow)

```mermaid
sequenceDiagram
    actor A as Applicant
    actor S as Staff
    participant W as Web pages
    participant Svc as AdoptionApplicationService
    participant St as JSON store

    A->>W: POST /animals/3/apply (applicant ID)
    W->>W: Validate input (SR-03)
    W->>Svc: Submit(animal 3, applicant ID)
    Svc->>Svc: Check animal is available (SR-02)
    Svc->>St: Save application, status Submitted
    Svc-->>W: Application reference
    W-->>A: Redirect to receipt (SR-04)

    S->>W: Sign in (SR-06)
    S->>W: POST approve(application)
    W->>Svc: Approve(id, reviewer)
    Svc->>Svc: Check staff authority (SR-07)
    Svc->>Svc: Check status is Submitted (SR-08)
    Svc->>St: Save Approved, placement, closures and history together (SR-09, SR-11)
    Svc-->>W: Approved
    W-->>S: Updated list
```

## 4. Sequence Diagram: Competing and Unauthorized Decisions (alternative flow)

```mermaid
sequenceDiagram
    actor S1 as Staff 1
    actor S2 as Staff 2
    actor U as Applicant
    participant Svc as AdoptionApplicationService
    participant St as JSON store

    U->>Svc: Approve(A) without staff role
    Svc-->>U: Refused before reading the case (SR-07)

    par Overlapping approvals for the same animal
        S1->>Svc: Approve(A)
    and
        S2->>Svc: Approve(B)
    end
    Note over Svc: Decisions are serialized and eligibility is rechecked when writing (SR-10)
    Svc->>St: A Approved, placement stored, B Closed
    Svc-->>S1: Approved
    Svc-->>S2: Conflict (409), nothing changed
    S2->>Svc: Retry Approve(B)
    Svc-->>S2: Conflict (409), still one placement
```

## 5. State Diagram: Adoption Application

```mermaid
stateDiagram-v2
    [*] --> Submitted : Submit [animal available, valid input]
    Submitted --> Approved : Approve [staff, animal not placed]
    Submitted --> Rejected : Reject [staff]
    Submitted --> Closed : Another case approved for the same animal
    Approved --> [*]
    Rejected --> [*]
    Closed --> [*]
```

Any transition that is not shown is refused and leaves the stored data unchanged (SR-08). The animal is shown as Adopted once one of its applications is approved (K-06A).

## 6. Relation to Requirements and Changes

| Model | Requirements it explains | How it changed |
|---|---|---|
| Use case | UR-01 to UR-06 | No change since 0.1 |
| Class | SR-04, SR-09, SR-11, SR-12 | 0.2 changed Placement from planned to a logical link after K-06A, because the Approved application already identifies it. 0.3 adds the history `Reason`, which K-06A stores and DEF-01 made visible |
| Sequence, normal flow | SR-02 to SR-09, SR-11 | No change since 0.1 |
| Sequence, competing and unauthorized | SR-07, SR-10, NFR-04 | No change since 0.1 |
| State | SR-08, SR-09, SR-11 | No change since 0.1. Closed was planned here and implemented in K-06A |
