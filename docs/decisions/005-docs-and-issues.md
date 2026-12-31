# 005. Documents in the repository, work in Issues

**Date:** 2026-12-31

**Question.** Where should documentation and the history of changes be kept?

**Decision.** Each place answers its own question:

| Where | Question |
|---|---|
| GitHub Issues | What we are doing |
| `docs/*.md` | How it is now |
| `docs/decisions/` | Why so |
| `CLAUDE.md` | What to know before editing the code next to it |

**Why.** The files change in the same commit as the code and go through the same review, so they go stale less. Claude reads them without network access.

**Rejected.** GitHub Wiki: it lives apart from the code.

**Limitation.** The repository is public. Unfixed security problems are not described in issues or documents until the fix is running on the server.
