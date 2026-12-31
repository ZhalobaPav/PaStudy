# 002. Errors are passed as exceptions

**Date:** 2026-12-22

**Question.** Exceptions or a result object (`BaseResponse`, Result)?

**Decision.** A service throws a descendant of `DomainException`, the global handler turns it into an HTTP code.

**Why.** An exception cannot be missed by accident. With `BaseResponse.Failure` that had already happened: without a `return` the code carried on. Besides, a failure came back with code 200.

**Rejected.** The Result pattern. It fits when a failure is an ordinary outcome rather than an error. One such case was kept: a bulk operation returns a summary of what succeeded and what did not.

Old code with `BaseResponse` is marked `AD-17`.
