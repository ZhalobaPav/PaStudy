# PaStudy architecture (backend)

**Status:** approved 2026-12-22
**Style:** Clean Architecture with a service layer
**Covers:** `PavStudy.API`, `PaStudy.Core`, `PaStudy.Infrastructure`, `PaStudy.Contracts`, `PaStudy.NotificationService`. The Angular frontend is not described here.

New code follows these rules. Existing code that does not is listed in the [deviation register](architecture-deviations.md) and marked in the code with an `ARCH-DEVIATION` comment.

## Approved decisions

| Question | Decision | Why |
|---|---|---|
| Style | Clean Architecture + services | The projects are already split this way. The logic has to move, not the structure. |
| Data access from an endpoint | Through a service if something has to be decided. Otherwise straight to the repository | [Decision 001](decisions/001-services-when-needed.md) |
| Errors | Domain exceptions + one global handler | [Decision 002](decisions/002-exceptions-for-errors.md) |
| Tracking deviations | Register in `docs/` + markers in the code | A deviation is visible both in the overview and while editing the file. |

## Layers

```mermaid
flowchart LR
    API["PavStudy.API<br/>endpoints, DI, HTTP"] --> Core["PaStudy.Core<br/>entities, services, interfaces"]
    API -. "Program.cs only" .-> Infra["PaStudy.Infrastructure<br/>EF Core, Identity, Cloudinary"]
    Infra --> Core
    Core --> Contracts["PaStudy.Contracts<br/>broker messages"]
    Notif["PaStudy.NotificationService"] --> Contracts
```

An arrow means "knows about". Core knows about neither API nor Infrastructure.

| Layer | What lives here | What never does |
|---|---|---|
| **API** | Routes, authorization requirements, reading `userId` from the token, the global error handler | Business rules, `DbContext` |
| **Core** | Entities, DTOs, services with business rules, interfaces of repositories and external systems | EF Core, ASP.NET, Cloudinary, `ClaimsPrincipal`, HTTP codes |
| **Infrastructure** | Repositories, `DbContext`, migrations, Identity, JWT, Cloudinary, the broker | Decisions about "is it allowed" and "how many points" |

## Request path

```
Something to decide:  Endpoint  →  I…Service  →  I…Repository  →  DB
Just data:            Endpoint  →  I…Repository  →  DB
```

Both interfaces are declared in Core. [Rule 2](#2-the-endpoint-is-thin) says which path applies.

## Rules

Rules 1–5 follow directly from the approved decisions. Rules 6–9 complement them: they were derived from the same style, so they deserve a separate review.

### 1. Dependencies point towards Core

Core references only Contracts. From the API, only `Program.cs` touches Infrastructure, to register dependencies.

### 2. The endpoint is thin

It takes data from the request, calls **one** method and returns the result. No `try/catch`, loops or business conditions. It depends on an interface from Core, not on a concrete class.

What to call depends on whether something has to be decided:

| Situation | What the endpoint calls |
|---|---|
| Just read or save, no conditions | Repository |
| Only the user's own data (filtered by `userId`) | Repository |
| Access check for a particular course or submission | Service |
| There is a rule: grade, status, deadline, limit | Service |
| The action involves several repositories | Service |

A role check alone does not need a service, the route does it (`RequireRole`). If a simple endpoint later gains a rule, it moves to a service. The rule does not go into the repository.

### 3. Business rules live in Core services

These include:

- course access checks;
- grading and progress;
- statuses, deadlines, limits;
- creating notifications as a consequence of an action.

Each rule has one implementation.

### 4. A repository only reads and writes

- It does not check permissions or decide whether an action is allowed.
- It does not call other repositories. A service combines several repositories.
- It **may** return DTOs projected with `Select`. For reads this is fine and more efficient than loading entities.
- It **may** filter by `userId` when the service passes it as a parameter.

### 5. Errors: domain exceptions

A service throws a descendant of `DomainException`, and the global handler in the API turns it into `ProblemDetails`.

| Exception | HTTP |
|---|---|
| `BadRequestException` | 400 |
| `ForbiddenException` | 403 |
| `NotFoundException`, `NotEnrolledException` | 404 |
| Any other | 500, without details for the client, with a full log entry |

401 is returned by the authentication middleware through `RequireAuthorization()`. `ArgumentNullException` and `NotSupportedException` remain for programmer errors, not user errors.

### 6. The user is passed as `userId`

`ClaimsPrincipal` does not leave the API. The route group checks the role (`RequireRole`), and the service checks access to a particular course.

### 7. Only DTOs go outside

Services return DTOs or simple values. EF entities do not reach API responses.

### 8. External systems sit behind an interface

The interface is in Core, the implementation in Infrastructure. This applies to Cloudinary, mail, the broker, Identity and the file system.

### 9. Location and names

- Interfaces: `Core/Interfaces/{Service,Repository,Factories}`.
- Service implementations: `Core/Services`. If a service needs an external technology, `Infrastructure/Services`.
- Async methods end in `Async` and take a `CancellationToken` as the last parameter.

## Example

This is how deleting an assignment should look. It is the target, the code does it differently for now (see AD-05 and AD-13).

```csharp
// API: HTTP only
public async Task<IResult> DeleteAssignment(
    int id, IAssignmentService service, ClaimsPrincipal user, CancellationToken ct)
{
    await service.DeleteAsync(id, user.FindFirstValue(ClaimTypes.NameIdentifier)!, ct);
    return Results.NoContent();
}

// Core: the rules
public async Task DeleteAsync(int assignmentId, string userId, CancellationToken ct)
{
    var assignment = await _assignments.GetWithSectionAsync(assignmentId, ct)
        ?? throw new NotFoundException("Assignment not found");

    if (!await _teachers.TeachesCourseAsync(userId, assignment.Section.CourseId, ct))
        throw new ForbiddenException("You do not teach this course");

    assignment.IsDeleted = true;
    await _assignments.SaveAsync(ct);
}
```

## Not decided yet

**Transactions.** Every repository currently calls `SaveChangesAsync` itself, so an action of several steps is not atomic. For example, a grade may be saved while the course progress is not. Options: an `IUnitOfWork` controlled by the service, or an explicit transaction only where it is needed. This has to be decided before moving AD-09 and AD-10.

## Working with deviations

- **New code** adds no deviations. If there is no other way, add an entry to the register first, then the marker in the code.
- **Editing a marked method?** Fix the deviation if that does not bloat the change.
- **Fixed it?** Remove the marker and set the status in the register to "Fixed".

Find all markers:

```powershell
git grep -n "ARCH-DEVIATION" -- "*.cs"
```
