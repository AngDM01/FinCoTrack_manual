# FinCoTrack

### Personal Finance Management System

`Web Application`

**Document:** Application Architecture

**Version:** 1.0

**Developed by:** Ángel Mena Coudin

---

## 1. Purpose and scope

This document is the single architecture reference for the FinCoTrack backend and frontend. It describes how those two application parts are organized and communicate, and lists the planned tools and programs. Product behavior is defined in the [SRS](../requirements/FinCoTrack_SRS_v1.md); database entities and constraints are defined in the [Database Design](../design/database/FinCoTrack_DataBase_Design.md).

## 2. Application overview

FinCoTrack is a browser-based application with a Vue frontend, an ASP.NET Core backend, and a relational database. PostgreSQL is the currently implemented provider. The frontend communicates with the backend through a REST API using JSON over HTTPS. The backend is the authority for authentication, ownership checks, validation, persistence, and financial calculations.

The backend is a modular monolith organized using Clean Architecture principles. The frontend is a single-page application organized by user-facing feature. They are separate application parts, not separately deployed microservices.

```mermaid
flowchart LR
    U[User] --> FE[Vue 3 Frontend]
    FE -->|HTTPS REST / JSON| API[ASP.NET Core API]
    API --> APP[Application Use Cases]
    APP --> DOM[Domain Rules]
    APP --> INF[Infrastructure]
    INF -->|EF Core / provider adapter| DB[(Configured database)]
```

## 3. Backend architecture

### 3.1 Structure

The backend is one deployable application split into four projects:

```text
FinCoTrack.Api                 HTTP entry point and dependency composition
FinCoTrack.Application         Use cases, DTOs, validation, and interfaces
FinCoTrack.Domain              Business entities and invariants
FinCoTrack.Infrastructure      EF Core, Identity persistence, and database providers
```

Within each Application feature, group commands, contracts, abstractions, and services in subfolders when the feature grows beyond a few files. For example, user registration is organized as `Users/Registration/{Commands,Contracts,Abstractions,Services}`.

Dependencies point inward: Application owns the use cases and persistence interfaces; Infrastructure implements those interfaces; Api composes the implementations and exposes the application. Domain and Application do not depend on EF Core, a database provider, or ASP.NET Core. Infrastructure selects a provider implementation through `IDatabaseProvider` and the `Database:Provider` setting.

Organize the application by capability: Users/Identity, Categories, FinancialPeriods, Expenses, Dashboard, and Reports.

### 3.2 Responsibilities

- **API:** Expose the JSON REST contract under `/api/`, authenticate and authorize requests, validate request shape, invoke application use cases, return consistent responses, and publish OpenAPI documentation. It contains no financial business rules.
- **Application:** Implement use cases and application services, normalize and validate business input, and define persistence ports such as repositories. Coordinate registration, category creation, period creation/list/detail, income/budget/savings updates, expense recording, period closure, reports, dashboard queries, and account deletion.
- **Domain:** Represent `FinancialPeriod`, `Category`, and `Expense` behavior and enforce invariants such as nonnegative income, budget, and savings; budget not exceeding income; positive expense amounts; user-owned categories; and closed-period immutability during normal use.
- **Infrastructure:** Configure ASP.NET Core Identity, EF Core, the selected database provider, provider-specific mappings and migrations, and repository adapters implementing Application interfaces. Adapters map persistence/framework types to Application contracts and do not normalize or apply business rules to incoming data. Log persistence/Identity rejection codes without credentials or personal data. PostgreSQL/Npgsql is the current provider implementation.

### 3.3 Backend rules and data flow

- ASP.NET Core Identity manages registration, sign-in, password hashing, and authentication. The planned browser application uses secure, HttpOnly cookies and CSRF protection for state-changing requests.
- Derive the owner ID from the authenticated principal. Scope every category, period, expense, report, and dashboard operation to that owner; never trust a client-supplied owner ID.
- A category is created for one user and is available only to that user. Expense category is optional; a null category is presented and grouped as “Uncategorized” (“Sin categoría”).
- Income, budget, and savings are values on a Financial Period; income and savings are not separate transaction records. Savings is stored independently and does not change the current income, budget, expense, or remaining-balance formulas.
- The backend computes expense totals, remaining budget, unallocated income, report breakdowns, and dashboard data from persisted records. Remaining budget may be negative.
- Closing a period stores its closure timestamp and makes it read-only during normal use. Account deletion is the explicit exception: it removes the user's Identity/profile record, categories, periods, and expenses through the configured cascade behavior.
- EF Core mappings and migration decisions are detailed in the Database Design document.

## 4. Frontend architecture

### 4.1 Structure

The frontend is a Vue 3 single-page application written in TypeScript and built with Vite. Use Pinia for shared state and organize screens by feature:

```text
src/
  app/             router, app shell, global setup
  views/
    auth/          registration, sign-in, session, account deletion
    categories/    user-owned category creation and selection
    periods/       list, details, income, budget, savings, closure
    expenses/      expense entry and review
    dashboard/     most recently closed period
    reports/       period figures and charts
  components/      reusable controls and feedback components
  services/        typed API client and transport configuration
  stores/          shared Pinia state
  types/           API request and response types
```

This is a logical organization within one frontend application, not a set of separately deployed applications.

### 4.2 Responsibilities and interaction

- Present authenticated users with their own periods, category choices, expenses, reports, and dashboard.
- Provide forms for user-created categories; show only the signed-in user's categories in expense selection.
- Present a null expense category as “Uncategorized” (“Sin categoría”) in expense review and reports.
- Let users view and update income, budget, and savings on open periods; show closed periods as read-only.
- Show the most recently closed period on the dashboard, including its recorded savings amount, or show the empty state when no period is closed.
- Provide an account deletion screen that explains the associated data removal and requires explicit confirmation.
- Use a shared typed API client for JSON requests to `/api/`. Send the authentication cookie and CSRF token/header as configured by the backend.
- Treat API responses as the source of truth for saved data and calculations. Client-side validation may give immediate feedback but cannot replace backend validation or ownership checks.
- Keep credentials and sensitive financial records out of browser local storage. Show clear loading, empty, validation, and failure states.
- Format dates using the `America/Costa_Rica` convention. Charts must include a readable text or table equivalent and must not communicate values through color alone.

## 5. Tools and programs

The following tools and programs are the planned project stack:

| Tool or program | Area | Use |
|---|---|---|
| .NET 10 SDK, C#, ASP.NET Core 10 | Backend | Implement and run the REST API and application layers. |
| ASP.NET Core Identity | Backend | Registration, authentication, password hashing, and account identity. |
| Entity Framework Core | Persistence | Object-relational mapping, entity configuration, and schema migrations. |
| Npgsql | Persistence | EF Core provider for PostgreSQL. |
| PostgreSQL 18 | Database | Relational persistence for identity and financial records. |
| Vue 3 | Frontend | Build the browser user interface. |
| TypeScript | Frontend | Type the frontend application and API contract. |
| Node.js and Vite | Frontend | Run the frontend development and build toolchain. |
| Pinia | Frontend | Manage shared frontend state. |
| REST, JSON, and OpenAPI | API contract | Exchange data between frontend and backend and document the API. |
| xUnit | Backend verification | Test backend domain, application, API, and persistence behavior. |
| Vitest | Frontend verification | Test frontend components and application logic. |
| Playwright | End-to-end verification | Exercise complete browser workflows. |
| Git and GitHub | Source control | Track source and documentation changes and host the repository. |
| GitHub Actions | Automation | Run repository CI/CD workflows. |
| diagrams.net (draw.io) | Design | Create and maintain entity and architecture diagrams. |

## 6. Related documents

- [Software Requirements Specification](../requirements/FinCoTrack_SRS_v1.md)
- [Database Design](../design/database/FinCoTrack_DataBase_Design.md)
