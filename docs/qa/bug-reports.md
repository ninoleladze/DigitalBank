# DigitalBank — Defect Report

**Tester:** Nino Leladze
**Date:** 2026-12-14
**Environment:** Live demo API — `https://digitalbank-api.onrender.com`, build `main` @ `d7490c5`
**Method:** manual / exploratory API testing (see [`test-cases.md`](test-cases.md); the
automated Newman suite covers only non-destructive cases and all of it passes).

Severity = impact on the system · Priority = suggested fix order.

Summary:

| ID | Title | Severity | Priority | Area |
|----|-------|----------|----------|------|
| BUG-01 | Register with a malformed email returns HTTP 500 and creates an unusable account | High | P1 | Auth / reliability |
| BUG-02 | Cross-currency transfer moves money 1:1 with no FX conversion | High | P1 | Transactions / functional |
| BUG-03 | No password-strength validation on registration | Medium | P2 | Auth / security |
| BUG-04 | User enumeration on forgot-password | Medium | P2 | Auth / security |

---

## BUG-01 — Register with a malformed email returns HTTP 500 and creates an unusable account

- **Severity:** High · **Priority:** P1
- **Related case:** TC-06
- **Endpoint:** `POST /api/Auth/register`

**Preconditions:** none (unauthenticated endpoint).

**Steps to reproduce:**
1. Send a register request with an email that has no valid format:
   ```
   POST /api/Auth/register
   { "firstName": "Qa", "lastName": "Bad", "email": "plainaddress", "password": "Password123!" }
   ```
2. Then call `POST /api/Auth/forgot-password/plainaddress`.

**Expected:** Step 1 returns `400` with a validation message ("Invalid email format") and
no user is created.

**Actual:** Step 1 returns **`500 Internal Server Error`**. Step 2 also returns **`500`**
(not `404 "User not found."`), which proves the user row **was** created before the crash:
registration persists the user first and then throws an unhandled exception while sending
the verification email to the invalid address. The account is left in the database,
unverified, and can never receive an email, so the user can neither log in nor recover it.

**Evidence:**
```
$ curl -i -X POST .../api/Auth/register -d '{"firstName":"Qa","lastName":"Bad","email":"plainaddress","password":"Password123!"}'
HTTP/1.1 500 Internal Server Error

$ curl -i -X POST .../api/Auth/forgot-password/plainaddress
HTTP/1.1 500 Internal Server Error      # a non-existent user would return 404
```
Control: a well-formed new email returns `201` as expected.

**Suggested fix:** validate the email format before creating the user; send the
verification email inside a try/catch (and/or after a successful commit) so a mail
failure returns a clean error and does not leave an orphaned account.

---

## BUG-02 — Cross-currency transfer moves money 1:1 with no FX conversion

- **Severity:** High · **Priority:** P1
- **Related case:** TC-20
- **Endpoint:** `POST /api/Transactions/transfer`

**Preconditions:** logged in as the demo user, who owns one **USD** account and one
**EUR** account.

**Steps to reproduce:**
1. Note the EUR account balance (0.00).
2. Transfer 10 from the USD account to the EUR account:
   ```
   POST /api/Transactions/transfer
   { "fromAccountId": <USD id>, "toAccountId": <EUR id>, "amount": 10 }
   ```
3. Read the EUR account and the resulting transaction.

**Expected:** either the amount is converted at an exchange rate (10 USD should **not**
become 10 EUR), or the transfer is rejected as an unsupported cross-currency operation.
The app advertises "multi-currency accounts" in its README, so correct FX handling is in scope.

**Actual:** `200 OK`. The USD account is debited 10 and the EUR account is credited
**10** — a straight 1:1 copy with no conversion. The transaction is stored with
`currencyCode: "USD"` even though the money landed in a EUR account. A user could move
value between currencies for free and corrupt their own balances.

**Evidence:**
```
EUR account balance before: 0.00 EUR
transfer 10 USD -> EUR account  =>  200 OK
transaction: { "amount": 10, "currencyCode": "USD", "transactionType": "Transfer", "status": "Completed" }
EUR account balance after: 10.00 EUR     # expected ~9.2 EUR at a real rate, or a rejection
```
(Test data was restored afterwards: the 10 was moved back and the temporary EUR account closed.)

**Suggested fix:** in `TransactionService.Transfer`/`SendMoney`, compare
`fromAccount.CurrencyCode` with the destination currency; if they differ, either apply a
conversion rate and record both the debit and credit in their own currencies, or reject
the request with a clear message.

---

## BUG-03 — No password-strength validation on registration

- **Severity:** Medium · **Priority:** P2
- **Related case:** TC-07
- **Endpoint:** `POST /api/Auth/register`

**Steps to reproduce:**
```
POST /api/Auth/register
{ "firstName": "Qa", "lastName": "Weak", "email": "qa.weak.<unique>@example.com", "password": "1" }
```

**Expected:** `400` — the password must meet a minimum strength rule (length, and ideally
a mix of character types), which a banking app should enforce.

**Actual:** `201 Created` — a single-character password `"1"` is accepted and the account
is created. The only password check is "not empty".

**Evidence:**
```
$ curl -i -X POST .../api/Auth/register -d '{"firstName":"Qa","lastName":"Weak","email":"qa.weak.1734...@example.com","password":"1"}'
HTTP/1.1 201 Created
{"status":201,"message":null,"value":"Verification email sent. Please check your inbox."}
```

**Suggested fix:** add a minimum-length and complexity rule (e.g. ≥ 8 characters with at
least one letter and one digit) in the register validation, and surface it on the client.

---

## BUG-04 — User enumeration on forgot-password

- **Severity:** Medium · **Priority:** P2
- **Related case:** TC-08
- **Endpoint:** `POST /api/Auth/forgot-password/{email}`

**Steps to reproduce:**
1. `POST /api/Auth/forgot-password/some-address-that-is-not-registered@nowhere.test`
2. `POST /api/Auth/forgot-password/sarah.mitchell@email.com` (a known account)

**Expected:** both return the **same** generic response (e.g. `200` "If the email exists,
a reset code has been sent"), so an attacker cannot tell which emails have accounts.

**Actual:** the unknown email returns `404 "User not found."` while the registered email
returns `200 "Reset code sent to your email."` The difference lets anyone check whether a
given email is registered. (The login endpoint leaks the same way: a registered but
unverified account returns "Please verify your email before logging in." instead of the
generic "Invalid credentials.")

**Evidence:**
```
$ curl -i -X POST .../api/Auth/forgot-password/nobody-1734...@nowhere.test
HTTP/1.1 404 Not Found
{"status":404,"message":"User not found.","value":null}

$ curl -i -X POST .../api/Auth/forgot-password/sarah.mitchell@email.com
HTTP/1.1 200 OK
{"status":200,"message":null,"value":"Reset code sent to your email."}
```

**Suggested fix:** always return the same generic success response from forgot-password
regardless of whether the email exists, and use a uniform "Invalid credentials" message
on login.

---

### Note on scope

Deposits can be made to one's own account with no funding source. This looks unusual for a
bank but is treated as an **intentional demo simplification**, not a defect, and is listed
as out of scope in the test plan.
