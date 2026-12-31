# 001. A service only where there is something to decide

**Date:** 2026-12-22

**Question.** Should every endpoint go through a service?

**Decision.** No. A service is needed for an access check to a course or a submission, a business rule, or several repositories. A plain read or write goes from the endpoint straight to the repository.

**Why.** A service that only passes the call on adds files and gives nothing.

**Rejected.** A mandatory service everywhere. That was in the first version of the rules and overburdened the project.

The exact rule: [architecture.md](../architecture.md#2-the-endpoint-is-thin).
