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
