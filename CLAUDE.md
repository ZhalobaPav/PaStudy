# PaStudy

Learning platform: Angular 17 + ASP.NET Core (.NET 10) + MSSQL.

## Where things are

- `src/PavStudy.API`, `src/PaStudy.Core`, `src/PaStudy.Infrastructure`, `src/PaStudy.Contracts`, `src/PaStudy.NotificationService`: backend. Rules in `.claude/rules/backend.md`.
- `src/PaStudy.Web/PaStudy.office`: frontend. Rules in the `CLAUDE.md` of that folder.
- `tests/PaStudy.UnitTests`: backend tests. What to test and how: `docs/testing.md`.
- `docs/architecture.md`: the approved backend architecture.
- `docs/architecture-deviations.md`: where the code still departs from it.
- `docs/frontend-issues.md`: known frontend problems (`FE-XX`) and the order of fixing.
- `docs/backend-issues.md`: known backend problems (`BE-XX`) and the order of fixing.
- `docs/domain.md`: roles, access, quizzes, points and progress. Read it before changing these rules and update it together with the code.
- `docs/decisions/`: why things are the way they are. Check the list in its `README.md` before proposing a different approach.
- `docs/design/`: page mockups, rules in its `README.md`.
- `tools/page-check/`: opens the app pages with demo data on a temporary database and saves screenshots next to the mockups. `node tools/page-check/run.mjs --help`.
- `.claude/agents/`: `reviewer`, `page-checker`, `test-writer`.
- Work is tracked in GitHub Issues (`gh issue list`). Put the issue number in the commit.

## Rules outrank existing code

Part of the code predates these rules and contradicts them. Write new code by the rules even when the file next to it does otherwise. Do not copy the old approach "for consistency".

Bring old code in line gradually: fix what you are changing anyway, as long as it does not bloat the change. Propose a large refactoring first.

## Common

- The backend enforces access and business rules. A frontend check is only a convenience for the user.
- A changed DTO or route affects both sides: update the frontend model too.
- Everything is in English: code, documentation, log messages, commits. Only text shown to users is in Ukrainian.
- No comments. Write one only for something very non-obvious that names and structure cannot express, and say why, not what. Delete needless comments in code you touch. `ARCH-DEVIATION` markers stay.
- Secrets never enter the repository: neither `appsettings*.json` nor `environment.*.ts`.
- Get new dependencies (NuGet, npm) approved first.

## Saving tokens

- Do not read `package-lock.json`, `Migrations/*.Designer.cs`, `PaStudyDbContextModelSnapshot.cs`. The database schema is visible in `Data/Configurations` and the entities.
- `docs/architecture-deviations.md` is large: find what you need with `git grep "AD-XX"`.
- The API folder is `PavStudy.API` (with a "v"), the rest are `PaStudy.*`.
- Names contain typos, search for them as they are: `Awnser`, `Reponses`, `contsants`, `intereceptor`, `Extenstions`, `Feadback`.
- Build the API project or the test project, not the solution: `NotificationService` does not compile.
- Deployment to Google is disabled in GitHub Actions (workflow `Deploy`), the site is moving to another host. Do not enable it unless asked.
