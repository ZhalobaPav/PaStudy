# Architecture deviation register

Deviations from the rules in [architecture.md](architecture.md) as of 2026-12-22. Every entry is **Open** unless stated otherwise.

This lists only departures from the pattern, not all bugs of the project. Where a deviation already causes an error, it is stated separately.

**Priority:** **P1** means the deviation already creates access holes or errors, or blocks other fixes. **P2** gets in the way of development and testing. **P3** is about tidiness.

Where in the code: `git grep -n "AD-05"`.

## Overview

| ID | Deviation | Rule | Priority |
|---|---|---|---|
| [AD-01](#dependencies) | Cloudinary in Core | 1, 8 | P2 |
| [AD-02](#dependencies) | `IFormFile` in Core | 1 | P3 |
| [AD-03](#dependencies) | `ClaimsPrincipal` in Core and repositories | 6 | P2 |
| [AD-04](#dependencies) | `EndpointGroupBase` in Infrastructure | 1 | P3 |
| [AD-05](#endpoints) | Endpoints bypass the service where there are rules or an access check | 2 | **P1** |
| [AD-06](#endpoints) | `IdentityService` without an interface | 2, 8 | P2 |
| [AD-07](#endpoints) | Business logic in endpoints | 2, 3 | P2 |
| [AD-08](#endpoints) | EF entities in API responses | 7 | P2 |
| [AD-09](#logic-in-repositories) | Quiz attempts and scoring in `QuizRepository` | 3, 4 | **P1** |
| [AD-10](#logic-in-repositories) | Grades and progress in `SubmissionRepository` | 3, 4 | **P1** |
| [AD-11](#logic-in-repositories) | Course rules in `CourseRepository` | 3, 4 | Fixed |
| [AD-12](#logic-in-repositories) | Enrolment rules in `EnrollmentRepository` | 3, 4 | Fixed |
| [AD-13](#logic-in-repositories) | Access and files in `AssignmentRepository` | 3, 4, 8 | P2 |
| [AD-14](#logic-in-repositories) | Rules in the student, teacher and notification repositories | 3, 4 | P3 |
| [AD-15](#logic-in-repositories) | Repositories call other repositories | 4 | P2 |
| [AD-16](#errors) | No global error handler | 5 | Fixed |
| [AD-17](#errors) | `BaseResponse` instead of exceptions | 5 | P2 |
| [AD-18](#errors) | Standard .NET exceptions for user errors | 5 | P2 |
| [AD-19](#errors) | HTTP codes in domain exceptions | 1, 5 | Fixed |
| [AD-20](#location-and-duplication) | Implementation in the interfaces folder | 9 | P3 |
| [AD-21](#location-and-duplication) | Services outside their layer | 4, 9 | P3 |
| [AD-22](#location-and-duplication) | Two implementations of quiz scoring | 3 | **P1** |
| [AD-23](#location-and-duplication) | `NotificationService` depends on Core repositories | 1 | P2 |

## Dependencies

**AD-01. Cloudinary in Core.** `CloudinaryService` and the `CloudinaryDotNet` package are in Core, and `IImageService` is declared in the same file.
*Target:* `IImageService` in `Core/Interfaces/Service`, the class and the package in Infrastructure.

**AD-02. `IFormFile` in Core.** The ASP.NET type is used by `IFileService`, `FileService`, `IUploadFactory`, `UploadFactory`, `CreateAttachmentRequest` and `IAssignmentRepository.SaveFileAsync`.
*Target:* the endpoint passes a `Stream`, the file name and the content type. `CreateAttachmentRequest` is not used anywhere and can be deleted.

**AD-03. `ClaimsPrincipal` in Core and repositories.** It is accepted by four repository interfaces (`Assignment`, `Course`, `Submission`, `Teacher`), `IOverviewService` and `SubmissionMapping`.
*Target:* a `string userId` parameter.
*Already an error:* `SubmissionMapping.MapToTaskDto` takes the email from the token of the current user. So the response after grading has the **teacher's** email in the student field.

**AD-04. `EndpointGroupBase` in Infrastructure.** Because of this base class every endpoint file imports Infrastructure.
*Target:* the class is in the API.

## Endpoints

**AD-05. Endpoints bypass the service where it is needed.** 5 endpoints remain that have a rule or an access check but call the repository directly. They do check access, just not in the right place:

| Group | Methods |
|---|---|
| `Assignment` | `GetAssignments`, `SaveAnswer`, `SubmitAnswers`, `DeleteAssignment` |
| `Submission` | `GradeSubmissionTask` |

Another 11 methods have already moved to `CourseService`, `EnrollmentService`, `SubmissionService`, `AssignmentService` and `QuizAttemptService`. They check course access through `ICourseAccessService`.

Direct repository calls in `GetAllCategories`, `CreateCategory`, `GetGroups`, `GetNotifciationsAsync`, `GetCourses`, `GetCourseById`, `GetCategories`, `GetNotes` are **not** a deviation.

*Target:* a call through a service.

**AD-06. `IdentityService` without an interface.** `Auth` depends on a concrete class from Infrastructure. The class itself combines three jobs: Identity and JWT, creating a student or teacher profile, managing a transaction.
*Target:* `IIdentityService` in Core. A Core service creates the profile.

**AD-07. Business logic in endpoints.**

- `Auth.Register`: the rule "public registration creates only a student". It was added together with a security fix; its place is in a service.
- `Auth.BulkRegister`: the loop and the counting of results.
- `Notification.SendCourseInviteAsync` and `RespondToInviteAsync`: the invitation text and the "accept, then enrol" scenario. Neither method is connected to a route.

**AD-08. EF entities in API responses.** `IAssignmentService` returns `Assignment` and `Section`, `ICategoryRepository` returns `Category`, and they go to the client as they are.
*Target:* DTOs. Otherwise a table change alters the API, and navigation properties may cause a cycle in JSON.

## Logic in repositories

**AD-09. `QuizRepository`.** Starting an attempt, checking time, scoring answers and changing the status.
*Target:* `QuizAttemptService` in Core. The service already exists but only checks access for now. `IScoringService` does the scoring (see AD-22).

**AD-10. `SubmissionRepository`.** `GradeSubmissionAsync` checks permissions and grade limits and creates a notification. `UpdateCourseProgress` calculates progress and completes the course.
*Target:* `SubmissionService` and a separate progress service.

**AD-11. `CourseRepository`. Fixed.** The rules for creating and editing moved to `CourseService`, the route checks the role for `GetNotes`.

**AD-12. `EnrollmentRepository`. Fixed.** The enrolment rules moved to `EnrollmentService`.

**AD-13. `AssignmentRepository`.** `GetSectionsAsync` and `DeleteAssignmentAsync` check access, `AddAttachmentsToAssignment` creates attachments through a factory, `SaveFileAsync` writes a file to disk.
*Target:* `AssignmentService` checks access. Nobody calls `SaveFileAsync`, `AddAttachmentsToAssignment`, `GetQuizForPassingAsync` and `GetAssignmentsAsync`, they can be deleted.

**AD-14. Student, teacher and notification repositories.** `CreateStudentAsync` and `CreateTeacherAsync` check that the profile is unique, `CanUserManageCourse` and `IsTeacher` check the role, `RespondToInvitationAsync` decides whether an invitation can be answered.
*Target:* the checks are in services. Nobody calls `IsTeacher`.

**AD-15. Repositories call other repositories.**

| Repository | Depends on |
|---|---|
| `AssignmentRepository` | `ITeacherRepository`, `IStudentRepository` (unused) |
| `QuizRepository` | `ISubmissionRepository`, `IStudentRepository` |
| `SubmissionRepository` | `ITeacherRepository`, `INotificationRepository` |

*Target:* a service combines them. This disappears together with AD-09 – AD-13.

## Errors

**AD-16. Global error handler. Fixed.** `GlobalExceptionHandler` in the API, `try/catch` removed from the endpoints.

**AD-17. `BaseResponse` instead of exceptions.** `AssignmentService` returns `Failure`, and the client gets HTTP 200 with `succeeded: false`. `Auth.Login` with `AuthResultDto` behaves the same way: a wrong password gives 200.
*Target:* domain exceptions.
*Note:* `login.component.ts` in the frontend reads `succeeded`, so both have to change together.

**AD-18. Standard .NET exceptions.** `ArgumentException`, `KeyNotFoundException`, `InvalidOperationException`, `UnauthorizedAccessException` and plain `Exception` instead of domain ones. The handler turns them into 500. `ArgumentNullException` and `NotSupportedException` are fine for programmer errors.
There are **no** markers in the code, because there would be too many. To find them:

```powershell
git grep -nE "throw new (Exception|UnauthorizedAccess|KeyNotFound|InvalidOperation|Argument|NotSupported)" -- "*.cs"
```

**AD-19. HTTP codes in domain exceptions. Fixed.** `StatusCode` is removed, `GlobalExceptionHandler` determines the code.

## Location and duplication

**AD-20. Implementation in the interfaces folder.** `QuizSubmissionService` is in `Core/Interfaces/Service`.
*Target:* `Core/Services`.

**AD-21. Services outside their layer.** `OverviewService` only combines repositories, so its place is in Core. `AttachmentService` works with `DbContext` directly. Nobody calls its method, although the service itself is injected into `AssignmentService`, so it can be deleted.

**AD-22. Two implementations of quiz scoring.** `ScoringService` and `QuizRepository.SubmitAttemptAsync` count points differently. For a question with several answers the first looks at one option, the second compares the whole set.
*Target:* one implementation in `ScoringService` by the rules from `QuizRepository`, because those are the ones quiz attempts use.

**AD-23. `NotificationService` depends on Core repositories.** `NotificationHub` and `SubmissionGradedConsumer` inject repositories, but the project does not reference Infrastructure, so it has no implementations.
*Target:* it gets everything it needs in a message from Contracts.
*Already an error:* the project does not compile.

## Order of fixing

1. **The decision about transactions**, then **AD-09, AD-10 and AD-22** together with the rest of AD-05.
2. **AD-17 and AD-08** together with the frontend changes.
3. The rest, when the relevant file is being edited.
