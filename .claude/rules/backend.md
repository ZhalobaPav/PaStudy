---
paths:
  - "src/PavStudy.API/**"
  - "src/PaStudy.Core/**"
  - "src/PaStudy.Infrastructure/**"
  - "src/PaStudy.Contracts/**"
  - "src/PaStudy.NotificationService/**"
  - "tests/**"
---

# Backend

Full rules with explanations: `docs/architecture.md`. Read it before adding a service, a repository or an endpoint group.

## Commands (from the repository root)

```powershell
dotnet build src/PavStudy.API/PavStudy.API.csproj
dotnet test --project tests/PaStudy.UnitTests
dotnet run --project src/PavStudy.API --launch-profile https
dotnet format PaStudy.sln --severity warn --diagnostics IDE0005 IDE0161
dotnet ef migrations add <Name> --project src/PaStudy.Infrastructure --startup-project src/PavStudy.API
```

## Layers

- Core does not depend on EF Core, ASP.NET or Cloudinary. Only on Contracts.
- API touches Infrastructure only in `Program.cs`.
- Interfaces in `Core/Interfaces`, services in `Core/Services`, repositories and external systems in Infrastructure.

## Endpoint

- Minimal API, a class derived from `EndpointGroupBase`. It calls one method and returns the result, without `try/catch` or business conditions.
- A group has `RequireAuthorization()` by default. Allow anonymous access explicitly and only where needed. Check the role with `RequireRole` on the route.
- A **service** is needed when there is an access check for a particular course or submission, a business rule, or several repositories. A plain read or write may go **straight to the repository**.
- Beyond the API pass `string userId`, not `ClaimsPrincipal`.

## Service and repository

- Business rules and access checks live only in services. Each rule has one implementation. Course access is checked by `ICourseAccessService`.
- A repository only reads and writes: it does not check permissions or call other repositories.
- For reads, project into a DTO with `Select` and add `AsNoTracking()`. Paging always has an `OrderBy`.
- Do not run parallel queries on one `DbContext`.
- Return DTOs to the outside, not entities.
- Async methods: `Async` suffix, `CancellationToken` as the last parameter, and pass it on.

## Errors

- Throw descendants of `DomainException`: `NotFoundException`, `ForbiddenException`, `BadRequestException`. Not `BaseResponse.Failure` and not `Exception`.
- `GlobalExceptionHandler` in the API turns them into an HTTP code. Standard .NET exceptions become 500.
- Never return a stack trace or an exception object to the client.
- A bulk operation does not fail on the first error but returns a summary: what succeeded and what did not, with the reason.

## Migrations

Do not edit an applied migration, create a new one. Check the generated code for data loss.

## Deviations

A `// ARCH-DEVIATION AD-XX` comment marks code that breaks the architecture. Do not use it as a model. Once fixed, remove the marker and update the status in `docs/architecture-deviations.md`.
