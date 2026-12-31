# 003. Teachers are created by teachers

**Date:** 2026-12-22

**Question.** Where does a teacher account come from?

**Decision.** Open registration always creates a student, the role in the request is ignored. Teachers are added by another teacher through `bulk-register`.

**Why.** The person registering cannot be trusted with the role. The system has no separate administrator, and the bulk registration route already existed.

**Consequence.** The first teacher has to be appointed by hand in the database: [first-run.sql](../first-run.sql). If an administrator role appears, this decision should be reviewed.
