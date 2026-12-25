# System Models

- Work items: K-03, K-21
- Version: 1.0
- Related: [Requirements](Requirements.md), [Architecture](Architecture.md)
- Code baseline: `main` at `aceaf98`

The models match Requirements.md 1.3, including CR-02 (temporary closure) and CR-03 (cancelled placement). A placement is the single Approved application of an animal, so `Placement` is a logical link rather than a stored record.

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
        uc9(["Cancel placement"])
        uc10(["Close or reopen animal"])
    end

    applicant --- uc1
    applicant --- uc2
    applicant --- uc3
    staff --- uc4
    staff --- uc5
    staff --- uc8
    staff --- uc9
    staff --- uc10
    uc5 -. includes .-> uc6
    uc5 -. includes .-> uc7
    uc6 -. requires .-> uc4
    uc7 -. requires .-> uc4
    uc9 -. requires .-> uc4
    uc10 -. requires .-> uc4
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
| Cancel placement | UR-05, SR-07, SR-14 |
| Close or reopen animal | UR-07, SR-07, SR-15 |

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
        Cancelled
    }
    class CancellationReason {
        <<enumeration>>
        Withdrew
        DidNotCome
    }
    class AnimalClosure {
        +int AnimalId
        +DateTimeOffset ClosedAt
        +string ReviewerId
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
        +CancelPlacement(id, reviewer, reason) AdoptionApplication
        +CloseToApplications(animal, reviewer)
        +ReopenToApplications(animalId, reviewer)
        +IsPlaced(animalId) bool
        +IsClosedToApplications(animalId) bool
        +Find(id) AdoptionApplication
    }
    class StaffAccounts {
        +IsValid(staffId, accessCode) bool
    }

    ShelterAnimal "1" --> "0..*" AdoptionApplication : receives
    AdoptionApplication "1" *-- "1..*" ApplicationHistoryEntry : history
    AdoptionApplication --> ApplicationStatus
    ShelterAnimal "1" --> "0..1" Placement : placed by
    ShelterAnimal "1" --> "0..1" AnimalClosure : closed by staff
    Placement "1" --> "1" AdoptionApplication : approved case
    AdoptionApplicationService --> AdoptionApplication : stores (JSON)
    AdoptionApplicationService --> AnimalClosure : stores (JSON)
    AdoptionApplicationService ..> CancellationReason : requires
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
    Svc->>Svc: Check animal is available and not closed or placed (SR-02)
    Svc->>St: Save application, status Submitted
    Svc-->>W: Application reference
    W-->>A: Redirect to receipt (SR-04)

    S->>W: Sign in (SR-06)
    S->>W: POST approve(application)
    W->>Svc: Approve(id, reviewer)
    Svc->>Svc: Check staff authority (SR-07)
    Svc->>Svc: Check status is Submitted and animal is not closed (SR-08)
    Svc->>St: Save Approved, placement, closures and history together (SR-09, SR-11)
    Svc-->>W: Approved
    W-->>S: Updated list
```

## 4. Sequence Diagram: Competing and Unauthorized Decisions (failure path)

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
    S1->>Svc: CancelPlacement(A, the applicant withdrew)
    Svc->>Svc: Check authority, reason and status Approved (SR-07, SR-14)
    Svc->>St: A Cancelled, B stays Closed (SR-11)
    Svc-->>S1: Animal available again
    S2->>Svc: CancelPlacement(A) again
    Svc-->>S2: Conflict (409), nothing changed
```

## 5. State Diagram: Adoption Application

```mermaid
stateDiagram-v2
    [*] --> Submitted : Submit [animal available and not closed, valid input]
    Submitted --> Approved : Approve [staff, animal not placed or closed]
    Submitted --> Rejected : Reject [staff]
    Submitted --> Closed : Another case approved for the same animal
    Approved --> Cancelled : Cancel [staff, reason]
    Approved --> [*]
    Rejected --> [*]
    Closed --> [*]
    Cancelled --> [*]
```

Any transition that is not shown is refused and leaves the stored data unchanged (SR-08). Rejection stays possible while the animal is temporarily closed.

### 5.1 Animal

```mermaid
stateDiagram-v2
    state "Temporarily closed" as TemporarilyClosed
    [*] --> Available
    [*] --> Unavailable : Fixed in the catalog
    Available --> Adopted : An application is approved
    Adopted --> Available : The placement is cancelled [staff, reason]
    Available --> TemporarilyClosed : Close [staff]
    TemporarilyClosed --> Available : Reopen [staff]
```

Adopted is derived from the Approved application. Temporarily closed is stored as an `AnimalClosure`. An animal cannot be adopted and temporarily closed at the same time.

## 6. Relation to Requirements and Changes

| Model | Requirements it explains | How it changed |
|---|---|---|
| Use case | UR-01 to UR-07 | 1.0 adds cancelling a placement (CR-03) and closing or reopening an animal (CR-02) |
| Class | SR-04, SR-09, SR-11, SR-12, SR-14, SR-15 | 0.2 changed Placement from planned to a logical link after K-06A, because the Approved application already identifies it. 0.3 adds the history `Reason`, which K-06A stores and DEF-01 made visible. 1.0 adds `Cancelled`, `CancellationReason` and `AnimalClosure` |
| Sequence, normal flow | SR-02 to SR-09, SR-11 | 1.0 adds the check for closed animals |
| Sequence, competing and unauthorized | SR-07, SR-10, SR-11, SR-14, NFR-04 | 1.0 adds the cancellation and its refused repeat |
| State | SR-08, SR-09, SR-11, SR-14, SR-15 | Closed was planned here and implemented in K-06A. 1.0 adds Cancelled and the animal states |
