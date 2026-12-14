# DigitalBank

Full-stack digital banking app: ASP.NET Core Web API + Angular.

## Live demo

| | URL |
|---|---|
| Web app | https://digitalbank-zev8.onrender.com |
| API | https://digitalbank-api.onrender.com |
| Swagger | https://digitalbank-api.onrender.com/swagger |

Demo login: `sarah.mitchell@email.com` / `Password123!`

> Hosted on Render's free plan: after ~15 minutes of inactivity the API sleeps, so the first request can take up to a minute.

## Screenshots

![Landing page](docs/screenshots/landing.png)

<table>
  <tr>
    <td width="50%"><b>Overview dashboard</b><br/><img src="docs/screenshots/dashboard.png" alt="Overview dashboard with total balance and recent transactions"/></td>
    <td width="50%"><b>Accounts</b><br/><img src="docs/screenshots/accounts.png" alt="Checking, savings and investment accounts"/></td>
  </tr>
  <tr>
    <td><b>Transfers and transaction history</b><br/><img src="docs/screenshots/transfers.png" alt="Transaction history with deposit, withdraw, transfer and send tabs"/></td>
    <td><b>Cards</b><br/><img src="docs/screenshots/cards.png" alt="Debit and credit cards with limits and block/activate actions"/></td>
  </tr>
  <tr>
    <td><b>Loans</b><br/><img src="docs/screenshots/loans.png" alt="Mortgage loan with repayment details"/></td>
    <td><b>Sign in / register</b><br/><img src="docs/screenshots/login.png" alt="Sign in and register page"/></td>
  </tr>
</table>

## Features

- Registration with e-mail verification, JWT login, password reset
- Multi-currency accounts (USD, EUR, GBP, GEL, JPY, CAD, CHF)
- Deposits, withdrawals, transfers between own accounts and sending money to others
- Debit and credit cards with daily limits, block/unblock
- Loans: apply, repayment schedule, payments
- Beneficiaries and standing orders
- Notifications, support tickets, devices and audit log
- Admin panel: users, loan approvals, support replies, statistics

## Tech stack

- **Backend:** .NET 10, ASP.NET Core Web API, Entity Framework Core, PostgreSQL (Npgsql), JWT, BCrypt, Swagger. Layers: Domain, Application, Infrastructure, Api.
- **Frontend:** Angular 21, Tailwind CSS
- **Hosting:** Render (Docker web service + static site), Neon PostgreSQL, Brevo SMTP

## QA

A full API test pack lives in [`docs/qa/`](docs/qa/): a test plan, 28 test cases
(equivalence partitioning, boundary values, decision tables, state transitions), and a
Postman collection runnable with **Newman** (27/27 assertions passing, non-destructive).
Manual testing logged 4 defects with evidence in [`docs/qa/bug-reports.md`](docs/qa/bug-reports.md).

```bash
npx newman run docs/qa/postman/DigitalBank.postman_collection.json \
  -e docs/qa/postman/DigitalBank.postman_environment.json
```

## Run locally

Requirements: .NET 10 SDK, Node.js 20+, PostgreSQL.

```bash
# API: set ConnectionStrings:Default in DigitalBank.Api/appsettings.json, then
dotnet run --project DigitalBank.Api   # applies migrations and seeds demo data

# Client
cd digital-bank-client
npm install
npx ng serve                           # http://localhost:4200
```

## Configuration (environment variables)

| Variable | Purpose |
|---|---|
| `ConnectionStrings__Default` | PostgreSQL connection string or `postgresql://` URL |
| `Jwt__Key` | JWT signing key |
| `Cors__Origins` | Allowed client origins, comma-separated |
| `Swagger__Enabled` | `true` to expose Swagger outside Development |
| `Email__Host`, `Email__Port`, `Email__Username`, `Email__Password`, `Email__Address` | SMTP settings for verification e-mails |
