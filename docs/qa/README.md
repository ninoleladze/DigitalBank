# DigitalBank — QA Pack

A small, self-contained QA package for the DigitalBank REST API, written as a
portfolio piece. It shows the full flow: plan → cases → automated tests → defects.

| File | What it is |
|---|---|
| [`test-plan.md`](test-plan.md) | Scope, approach, test design techniques, risks, entry/exit criteria, SDLC/STLC mapping. |
| [`test-cases.md`](test-cases.md) | 28 test cases with steps and expected results, each tagged with its design technique (EP / BVA / decision table / state transition). |
| [`postman/`](postman) | Postman collection + environment, runnable with Newman. |
| [`newman-run.txt`](newman-run.txt) | Saved output of the latest Newman run (27/27 assertions passed). |
| [`bug-reports.md`](bug-reports.md) | 4 defects found on the live API, with steps, evidence and severity. |

## Run the automated suite

```bash
npx newman run docs/qa/postman/DigitalBank.postman_collection.json \
  -e docs/qa/postman/DigitalBank.postman_environment.json
```

The suite logs in as the demo user, chains the JWT to the protected requests, and
checks happy paths, input validation and authorization. It is **non-destructive** —
it only reads data or sends requests the API rejects — so it changes no demo data
and can run repeatedly or in CI (see `.github/workflows/qa-newman.yml`).

> The API is on Render's free tier and sleeps after inactivity; the first request
> (a health check) wakes it, so the first run may take ~25 s longer.

## Defects found

Manual/exploratory testing found 4 issues (2 High, 2 Medium) — a 500 crash on
registration with a malformed email, cross-currency transfers with no FX conversion,
no password-strength rule, and user enumeration on forgot-password. Details and
evidence in [`bug-reports.md`](bug-reports.md).
