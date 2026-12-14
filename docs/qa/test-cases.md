# DigitalBank — Test Cases

**Author:** Nino Leladze · **Date:** 2026-12-14 · **Environment:** `https://digitalbank-api.onrender.com`

Legend — **Technique:** EP = equivalence partitioning, BVA = boundary value analysis,
DT = decision table, ST = state transition. **A/M:** A = automated in the Newman
collection, M = manual/exploratory. **Priority:** P1 (high) … P3 (low).

Preconditions common to most cases: the tester is logged in as the demo user
`sarah.mitchell@email.com` / `Password123!` and sends the returned JWT as
`Authorization: Bearer <token>`.

---

### Authentication

**TC-01 — Login with valid credentials** · EP · A · P1
- Steps: `POST /api/Auth/login` with the demo email and password.
- Expected: `200`; body `value` is a non-empty JWT string.

**TC-02 — Login with wrong password** · EP · A · P1
- Steps: `POST /api/Auth/login`, correct email, password `wrong-password`.
- Expected: `400`, message `Invalid credentials.`; no token.

**TC-03 — Login before email verification** · EP · M · P2
- Precondition: a seeded but unverified user (`james.rodriguez@email.com`).
- Steps: `POST /api/Auth/login` with valid password.
- Expected: `400`, message `Please verify your email before logging in.`

**TC-04 — Register with empty required field** · EP · A · P2
- Steps: `POST /api/Auth/register` with `firstName = ""`, other fields valid.
- Expected: `400`, message `First name is required.`

**TC-05 — Register with a valid new email** · EP · M · P1
- Steps: `POST /api/Auth/register` with a fresh, valid email and a strong password.
- Expected: `201`, message tells the user to check their inbox; account created unverified.
- Note: manual (creates a user) — not in the automated run.

**TC-06 — Register with a malformed email** · EP · M · P1
- Steps: `POST /api/Auth/register` with `email = "plainaddress"` (no `@`).
- Expected: `400` with a validation message; **no** user created.
- **Result: FAIL — returns `500` and creates an unusable account. See BUG-01.**

**TC-07 — Register with a 1-character password** · BVA · M · P2
- Steps: `POST /api/Auth/register`, valid email, `password = "1"`.
- Expected: `400` — password does not meet the minimum strength rule.
- **Result: FAIL — returns `201`, the weak password is accepted. See BUG-02.**

**TC-08 — Forgot-password for an unregistered email** · EP · M · P2
- Steps: `POST /api/Auth/forgot-password/{a-random-unused-email}`.
- Expected: `200` (or a generic message) so the API does **not** reveal whether the
  email is registered.
- **Result: FAIL — returns `404 "User not found."`, enabling user enumeration. See BUG-03.**

**TC-09 — Forgot-password for a registered email** · EP · A · P3
- Steps: `POST /api/Auth/forgot-password/sarah.mitchell@email.com`.
- Expected: `200`, message `Reset code sent to your email.`

---

### Accounts

**TC-10 — List my accounts** · — · A · P1
- Steps: `GET /api/Accounts`.
- Expected: `200`; `value` is an array; each item has `id`, `accountNumber`,
  `currencyCode`, `balance`, `accountStatus`.

**TC-11 — Get one of my accounts by id** · — · A · P2
- Steps: `GET /api/Accounts/{ownId}` for an id from TC-10.
- Expected: `200`; the returned `id` matches.

**TC-12 — Get a non-existent account** · EP · A · P2
- Steps: `GET /api/Accounts/99999999`.
- Expected: `404`, message `Account not found.`

**TC-13 — Access accounts with no token** · EP · A · P1
- Steps: `GET /api/Accounts` with no `Authorization` header.
- Expected: `401 Unauthorized`.

**TC-14 — Close an account that still has a balance** · DT · M · P2
- Steps: `DELETE /api/Accounts/{id}` for an account whose balance > 0.
- Expected: `400`, message `Cannot close account with remaining balance.`

---

### Transactions

Decision table for **transfer** (own-account transfer). Conditions: same account,
source active, sufficient balance.

| # | Same acct | Source active | Enough balance | Expected |
|---|---|---|---|---|
| R1 | no | yes | yes | 200 success |
| R2 | yes | — | — | 400 same account |
| R3 | no | yes | no | 400 insufficient |
| R4 | no | no | — | 400 not active |

**TC-15 — Transfer between own accounts (happy path)** · DT R1 · M · P1
- Steps: `POST /api/Transactions/transfer` between two own, active, same-currency accounts, amount ≤ balance.
- Expected: `200`; source debited and destination credited by the same amount.

**TC-16 — Transfer to the same account** · DT R2 · A · P2
- Steps: `POST /api/Transactions/transfer` with `fromAccountId == toAccountId`.
- Expected: `400`, message `Cannot transfer to the same account.`

**TC-17 — Withdraw more than the balance** · DT R3 / BVA · A · P1
- Steps: `POST /api/Transactions/withdraw`, amount `1000000000`.
- Expected: `400`, message `Insufficient balance.`

**TC-18 — Deposit zero** · BVA · A · P2
- Steps: `POST /api/Transactions/deposit`, amount `0`.
- Expected: `400`, message `Amount must be greater than zero.` (boundary: `0` invalid, `0.01` valid.)

**TC-19 — Deposit a negative amount** · EP · A · P2
- Steps: `POST /api/Transactions/deposit`, amount `-50`.
- Expected: `400`, amount must be greater than zero.

**TC-20 — Cross-currency transfer** · EP · M · P1
- Precondition: one USD account and one EUR account, both owned by the tester.
- Steps: `POST /api/Transactions/transfer` 10 from the USD account to the EUR account.
- Expected: the amount is **converted** at an FX rate (10 USD ≈ a different EUR figure),
  or the request is rejected as unsupported.
- **Result: FAIL — 10 is added to the EUR account 1:1 and the transaction is recorded
  in USD. No conversion. See BUG-04.**

**TC-21 — List transaction history** · — · A · P3
- Steps: `GET /api/Transactions`.
- Expected: `200`; `value` is an array.

---

### Cards — state transition (ST)

Card states: `Inactive → Active → Blocked → Active (unblock)`; `Expired` is terminal.

**TC-22 — Activate an inactive card** · ST · M · P2
- Steps: `PUT /api/Cards/{id}/activate` on a card in `Inactive` state.
- Expected: `200`; card becomes `Active`.

**TC-23 — Activate a card that is already active** · ST · M · P2
- Steps: `PUT /api/Cards/{id}/activate` on an `Active` card.
- Expected: `400`, message `Card is not in inactive state.` (invalid transition rejected.)

**TC-24 — Block then unblock a card** · ST · M · P2
- Steps: `PUT /api/Cards/{id}/block` then `PUT /api/Cards/{id}/unblock`.
- Expected: block → `200`, state `Blocked`; unblock → `200`, state `Active`.

**TC-25 — Unblock a card that is not blocked** · ST · M · P3
- Steps: `PUT /api/Cards/{id}/unblock` on an `Active` card.
- Expected: `400`, message `Card is not blocked.`

**TC-26 — Set a non-positive daily limit** · BVA · M · P3
- Steps: `PUT /api/Cards/daily-limit`, `dailyLimit = 0`.
- Expected: `400`, message `Daily limit must be greater than zero.`

---

### Loans

**TC-27 — Apply for a loan with a zero term** · BVA · M · P3
- Steps: `POST /api/Loans`, `termMonths = 0`, valid principal.
- Expected: `400`, message `Loan term must be greater than zero.`

**TC-28 — Pay more than the remaining loan balance** · BVA · M · P2
- Steps: `POST /api/Loans/payment`, amount greater than `remainingBalance`.
- Expected: `400`, message `Payment exceeds remaining loan amount.`
