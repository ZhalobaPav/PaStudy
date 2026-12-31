# Testing

**Status:** scenarios proposed 2026-12-31, waiting for approval. Only sample tests exist so far; they prove that the setup works.

## Tools

| | Backend | Frontend |
|---|---|---|
| Runner | xUnit v3 | Karma + Jasmine (came with Angular) |
| Substitutes | NSubstitute | Jasmine spies, `HttpTestingController` |
| Database | EF Core on in-memory SQLite | |
| Coverage | Coverlet, report by ReportGenerator | not collected |

GitHub Actions (`.github/workflows/tests.yml`) runs both sides on every pull request and on `main`, after checking the formatting and the linter. The backend coverage table is in the run summary, the detailed HTML report is the `backend-coverage` artifact. There is no minimum percentage yet: set one after the first group of tests is written.

## Commands

Backend, from the repository root:

```powershell
dotnet test --project tests/PaStudy.UnitTests
```

Frontend, from `src/PaStudy.Web/PaStudy.office`:

```powershell
npm test -- --watch=false --browsers=ChromeHeadless
```

## How we write tests

- Test behaviour described in [domain.md](domain.md), not the implementation. One test, one reason to fail.
- Backend names: `Method_Situation_Result`. The folders repeat those of the code. A frontend `*.spec.ts` lies next to its file.
- Services are tested with substituted repositories, repositories with `TestDatabase`. SQLite is not SQL Server: it does not check migrations or SQL Server specifics.
- Assert the exception type, not the Ukrainian text.
- What is "not decided yet" in [domain.md](domain.md) gets no tests until it is decided.
- No tests for code nobody uses: `ScoringService`, `QuizSubmissionService`, `QuestionAnswerFactory`, the unfinished `NotificationService`, seeding.

## Backend scenarios

### Priority 1: access and grades

**CourseAccessService**

- `EnsureTeaches`: a teacher of the course passes; a teacher of another course gets Forbidden; a missing course gives NotFound.
- `EnsureEnrolled`: an enrolled student passes; anyone else gets NotEnrolled.
- `EnsureMember`: a teacher of the course passes; an enrolled student passes; an outsider gets NotEnrolled.

**QuizRepository, submitting an attempt**

- Options: the exact set gives full points; a missing correct option gives 0; an extra option gives 0; no answer gives 0.
- Matching: all pairs give full points; 1 of 3 gives a third; two pairs with the same right-hand text accept either one.
- The score is the sum over questions, the maximum is the sum of their points.
- Someone else's attempt gives NotFound; a finished one gives BadRequest.
- After submission the status is Completed and the course progress is recalculated.

**QuizRepository, starting and saving**

- The first start creates an attempt; a second start returns the same one with the saved answers.
- A finished attempt is not continued, a new one is created.
- The first answer is added, a second answer to the same question replaces it.
- An answer after time runs out is rejected and the attempt becomes Expired.
- An answer to someone else's or a finished attempt is rejected.
- Only the teacher's view contains the correct answers.

**SubmissionRepository, grading**

- 0 and the maximum are accepted; −1 and maximum + 1 give BadRequest.
- A teacher of another course gets Forbidden; a missing submission gives NotFound.
- Grading saves the grade, the feedback and the Graded status, and sends one notification to the student.
- A repeated grading replaces the grade.

**SubmissionRepository, progress**

- 1 graded task of 4 assignments gives 25%.
- An ungraded submission does not count.
- The best of several quiz attempts counts (written as a sample).
- The final grade is the sum of tasks and quizzes.
- At 100% the enrolment becomes Completed.
- Another student's work and another course's work do not count.

### Priority 2: services

**SubmissionService**

- Someone who is not a student gets Forbidden; a student outside the course gets NotEnrolled; a missing assignment gives NotFound. Nothing is saved in any of these cases.
- A task is saved with the student's id, the Submitted status and the attachments.
- The list and a single submission are available only to a teacher of the course.

**CourseService**

- A student cannot create a course; a teacher creates one for themselves or for another teacher; an unknown teacher gives NotFound.
- Bulk creation: an empty list gives BadRequest; one bad entry does not stop the rest and appears in the summary.
- Only a teacher of the course updates it.

**EnrollmentService**

- A student enrols; a repeated enrolment adds nothing; a teacher gets Forbidden; a missing course gives NotFound.
- Bulk enrolment: an empty list gives BadRequest; new students are added and those already enrolled are counted as skipped; unknown emails only return a message.
- The gradebook is available only to a teacher of the course.

**QuizAttemptService**

- Only an enrolled student starts a quiz; a missing quiz gives NotFound.
- Only a teacher of the course views an attempt; a missing attempt gives NotFound.

**AssignmentService**

- Only a member of the course reads an assignment.
- Without access to the course, an assignment, a section or a list of sections is not saved. The form of the failure is not asserted: AD-17 will change it.
- With access they are saved.

**UserService**

- A teacher sees contacts, a student sees them empty.
- The filter returns students, teachers or both; students by default.

### Priority 3: conversions and the boundary

**MatchingOptions**

- Option ids do not depend on the order of pairs; equal texts become one option.
- A saved answer converted back gives the same option; an unknown option gives BadRequest.

**AssignmentFactory, QuestionFactory, AttachmentFactory**

- Each working type gets the right class and fields; an unsupported type is rejected.
- A matching question without pairs is rejected.
- An image without dimensions gets the default ones.

**QuizAttempt.IsExpired**

- Before the limit no, after the limit yes, for a finished attempt no.

**GlobalExceptionHandler**

- Each domain exception gives its code: 400, 403, 404.
- An unknown exception gives 500 without its message, and is logged.

**AssignmentRepository**

- A deleted assignment is not returned but stays in the database.

## Frontend scenarios

### Priority 1: taking a quiz and signing in

**QuizAttemptComponent**

- The time left is counted from `startedAt`, not from opening the page; the format is `mm:ss`.
- When time is up the quiz is submitted **once**. *Fails now: it is submitted every second until the page closes.*
- Leaving the tab twice only warns, the third time submits.
- After a reload the first unanswered question opens; if all are answered, the last one.

**QuizCardComponent**

- A saved answer is shown as selected.
- Ticking and unticking options sends the full current set.
- Choosing a pair keeps the pairs chosen earlier.

**AuthService**

- The role is read from a token with either the short or the full claim name; a broken token gives no role.
- After signing out there is no token and no role. *Fails now: the role stays until the page is reloaded.*

**LoginComponent**

- Success saves the token and opens the main page.
- A refusal shows a message and saves no token.
- The loader disappears in both cases.

**authCheckGuard, interceptors, HttpAuth**

- Without a token a protected page leads to sign-in, with a token it opens.
- The API address is added to requests but not to `assets/`; the token is added only when there is one.
- A 401 clears the storage and leads to sign-in.

### Priority 2: forms and lists

**TableComponent**

- It makes one first request, for page 1.
- "Show more" requests the next page and appends rows; after a failed request the same page is requested again.
- Changing a filter returns to page 1 and replaces the rows; an unchanged filter makes no request.
- There is no next page when fewer rows came than fit on one.

**CreateQuizBuilderComponent**

- Points are divided evenly, the last question gets the remainder: 10 for 3 gives 3.33, 3.33, 3.34.
- Changing the points of one question updates the maximum.
- Without questions, or with a past due date, it is not sent.
- Each question is sent with the data of its own type only.

**CreateAssignmentModalComponent**

- Without a title it is not sent, without a description it is.
- Images are uploaded first, and their temporary addresses in the text are replaced with the permanent ones.

**RegisterComponent and validators**

- Password: upper case, lower case and a digit are required (partly written as a sample).
- Different passwords make the form invalid.
- The due date must be in the future; an empty one is not this validator's concern.
- The group is sent as a number or `null`.

**FileUploadComponent**

- PDF, DOC and DOCX are accepted; another type or more than 10 MB shows an error and is not passed on.
- Exactly 10 MB is accepted; dragging works the same as choosing.

### Priority 3: small parts

- **LoaderService**: hidden only after the last request; extra `idle()` calls do not break the counter.
- **QuizSubmissionDetailsComponent**: marks chosen options, correct and wrong pairs; a missing answer is not correct.
- **PaInputComponent**: passes the value to the form and back, passes on touched and disabled.
- **CourseService, AssignmentService**: the right address, method and parameters; empty filters are not sent.
- **Pipes and user table**: a name without a middle name, an unknown status as a dash, no contact columns for a student.

## Order of work

1. Backend priority 1, then frontend priority 1 together with fixing the two failures marked above.
2. Priority 2 on both sides.
3. Priority 3. After that, set a minimum coverage for the backend.
