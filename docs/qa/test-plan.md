# DigitalBank — Test Plan

**Author:** Nino Leladze
**Date:** 2026-12-14
**System under test:** DigitalBank REST API
**Environment:** Live demo — `https://digitalbank-api.onrender.com` (Swagger at `/swagger`, health at `/health`)
**Build:** `main` @ commit `d7490c5`

---

## 1. Purpose

This document describes how the DigitalBank API is tested: what is in scope, the
approach, the test design techniques used, the risks, and the entry/exit criteria.
It is a portfolio artifact written to the structure of a real QA deliverable.

The test basis is the running API, its Swagger contract, and the application source
(service-layer business rules in `DigitalBank.Application/Services`).

## 2. Scope

### In scope
- **Auth:** register, login, email verification, forgot/reset password, change password.
- **Accounts:** create, list, get by id, close.
- **Transactions:** deposit, withdraw, transfer (own accounts), send money (by account number), history.
- **Cards:** issue, list, get, activate / block / unblock (state machine), daily limit.
- **Loans:** apply, list, get, make payment.
- **Authorization:** JWT-protected endpoints, ownership checks (one user must not reach another user's data).

### Out of scope
- UI / Angular client (this plan covers the API only).
- Email delivery content and SMTP (Brevo) — only the API's behaviour around it.
- Load / performance and security penetration testing beyond basic authz and
  input-validation checks.
- Deposit "funds from nowhere": the demo lets a user deposit to their own account
  with no funding source. This is an intentional demo simplification, not a defect.

## 3. Test approach

- **Black-box, API-level** testing against the live environment.
- **Positive (happy-path)** checks confirm each endpoint works for valid input.
- **Negative** checks confirm invalid input and unauthorized access are rejected
  with the correct HTTP status.
- **Automated regression:** a Postman collection (`docs/qa/postman/`) run with
  **Newman**, so the suite is repeatable and can run in CI. The automated suite is
  deliberately **non-destructive** — it uses read and validation-rejected calls only,
  so it changes no demo data.
- **Manual / exploratory:** cases that must create or move data (e.g. cross-currency
  transfer) are executed manually, with evidence, and are **not** baked into the
  automated run so repeated runs don't pollute the demo database.
- Defects found are logged in [`bug-reports.md`](bug-reports.md) with reproduction steps
  and evidence. Only defects actually observed on the live API are reported.

## 4. Test design techniques

Each case in [`test-cases.md`](test-cases.md) is tagged with the technique it uses:

| Technique | Where it is applied |
|---|---|
| **Equivalence partitioning** | Amounts (negative / zero / valid), email (valid / malformed), credentials (valid / invalid). |
| **Boundary value analysis** | Amount `0` vs `0.01`; withdrawal at exactly the balance vs one cent over. |
| **Decision table** | Transfer rules (ownership × active status × sufficient balance × same-account). |
| **State transition** | Card lifecycle: Inactive → Active → Blocked → Active (unblock), and invalid transitions. |

## 5. Test levels and types

- **Functional** — business rules (balances, limits, loan maths, card states).
- **Security (basic)** — authentication, authorization/ownership, user enumeration, password strength.
- **Contract** — response shape and HTTP status codes.

## 6. SDLC / STLC context

The project follows an iterative SDLC. QA activity maps to the STLC phases:

1. **Requirement analysis** — endpoints and rules derived from Swagger and the service layer.
2. **Test planning** — this document.
3. **Test design** — `test-cases.md` and the Postman collection.
4. **Environment setup** — live demo API + Newman.
5. **Test execution** — Newman run + manual cases; results recorded.
6. **Defect reporting** — `bug-reports.md`.
7. **Closure** — summary below, re-test after fixes.

## 7. Risks

| Risk | Mitigation |
|---|---|
| Render free tier cold start (~25 s) | A health-check request wakes the API before the run; timeouts are generous. |
| Tests polluting the shared demo database | Automated suite is read-only / validation-rejected; destructive cases are manual and cleaned up. |
| Demo data changing under us | Assertions avoid hard-coding exact balances; they assert types and invariants. |

## 8. Entry criteria

- API reachable and `/health` returns `ok`.
- Demo credentials valid (`sarah.mitchell@email.com` / `Password123!`).
- Newman installed (`npx newman`).

## 9. Exit criteria

- All planned cases executed.
- All automated (non-destructive) cases pass.
- Every failure is either fixed or logged as a defect with severity in `bug-reports.md`.

## 10. Deliverables

- This test plan.
- [`test-cases.md`](test-cases.md) — detailed cases.
- [`postman/`](postman/) — Postman collection + environment (Newman-runnable).
- [`bug-reports.md`](bug-reports.md) — defects found.

## 11. Summary of the first run (2026-12-14)

- Automated non-destructive suite: **all assertions passed** (happy paths and
  input/authz validation behave correctly).
- Manual / exploratory testing found **4 defects**: one High-severity reliability bug
  (register with a malformed email returns HTTP 500 and leaves an unusable account),
  one High-severity functional bug (cross-currency transfer moves money 1:1 with no
  FX conversion), and two Medium security issues (no password-strength rule; user
  enumeration on forgot-password). See [`bug-reports.md`](bug-reports.md).
