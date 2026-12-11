# FinCoTrack

### Personal Finance Management System

`Web Application`

**Document:** Database Design

**Version:** 1.0

**Database:** PostgreSQL

**Developed by:** Ángel Mena Coudin

---

## 1. Purpose

This document describes the proposed relational database for FinCoTrack.

A period owns one total income value, one allocated budget value, one savings amount, and zero or more expense records. Each user creates and owns their own categories; an expense may have a null category, which is displayed and grouped as “Uncategorized” (“Sin categoría”).

## 2. Entity relationship overview

![Entity relationship diagram](FinCoTrack_DataBase_Design.svg)

- A user may own zero or more categories and financial periods. Every category and period has exactly one owner.
- A financial period may contain zero or more expenses. Every expense belongs to exactly one period.
- An expense may have no category, or one category. A category may classify zero or more expenses.
- An assigned category must belong to the same user who owns the expense's period.

## 3. Entities and fields

The names below are conceptual EF Core properties. PostgreSQL table and column names should use one consistent naming convention. `Guid` maps to PostgreSQL `uuid`; monetary values map to `numeric(10,2)` as proposed by the diagram.

### 3.1 ApplicationUser

Authentication is managed by ASP.NET Core Identity. Use a custom Identity user with a `Guid` key to match the diagram's UUID identifier. Identity owns the credential fields and authentication metadata.

| Property | Type | Nullability | Notes |
|---|---|---|---|
| Id | `Guid` / `uuid` | Required | Primary key; corresponds to `userId`. |
| FirstName | `varchar(12)` | Required | Profile field from the diagram. |
| SecondName | `varchar(12)` | Optional | Profile field from the diagram. |
| FirstLastName | `varchar(12)` | Required | Profile field from the diagram. |
| SecondLastName | `varchar(12)` | Required | Profile field from the diagram. |
| NickName | `varchar(20)` | Required | Profile field from the diagram. |
| Email and password data | Identity-managed | Required as configured by Identity | Do not add a separate plain password or hand-managed hash column. Configure email/username uniqueness through Identity. |

### 3.2 Category

Represents a category created by and available only to its owning user for classifying expenses. Users may create as many categories as they need; categories are not shared or global.

| Property | Type | Nullability | Notes |
|---|---|---|---|
| CategoryId | `Guid` / `uuid` | Required | Primary key. |
| CategoryName | `varchar(12)` | Required | Category label. |
| CategoryColor | `char(6)` | Required | Six hexadecimal RGB characters, without `#`; default `FFFFFF`. |
| OwnerUserId | `Guid` / `uuid` | Required | Foreign key to the Identity user. |

The diagram associates categories with a user.

### 3.3 FinancialPeriod

Represents one named, user-defined accounting period.

| Property | Type | Nullability | Notes |
|---|---|---|---|
| FinancialPeriodId | `Guid` / `uuid` | Required | Primary key; `financePeriodId` in the diagram. |
| Name | `varchar(20)` | Required | User-provided sheet name. |
| TotalIncome | `numeric(10,2)` | Required | Total money available; defaults to `0.00`. |
| BudgetAmount | `numeric(10,2)` | Required | Amount allocated from income; defaults to `0.00`. This is the single general budget for the period. |
| SavingsAmount | `numeric(10,2)` | Required | User-recorded savings amount; defaults to `0.00`. It is not derived from other amounts. |
| StartDate | `date` | Required | User-selected start date. |
| CreatedAt | `timestamp with time zone` | Required | Creation instant. |
| ClosedAt | `timestamp with time zone` | Optional | Null while open; set to the closure instant when closed. This is also the final date/time shown to the user. |
| OwnerUserId | `Guid` / `uuid` | Required | Foreign key to the Identity user. |

Open/closed status is derived from `ClosedAt`: null means open; a value means closed. Savings are stored separately from income, budget, and expenses. The application should store timestamps as UTC instants and display them using `America/Costa_Rica`.

### 3.4 Expense

Represents an amount spent during one financial period.

| Property | Type | Nullability | Notes |
|---|---|---|---|
| ExpenseId | `Guid` / `uuid` | Required | Primary key. |
| Description | `varchar(20)` | Optional | Description of the expense. |
| Amount | `numeric(10,2)` | Required | Must be greater than zero. Do not default to zero. |
| ExpenseDate | `timestamp with time zone` | Required | Date/time of the expense. |
| FinancialPeriodId | `Guid` / `uuid` | Required | Foreign key to the owning financial period. |
| CategoryId | `Guid` / `uuid` | Optional | Foreign key to a category when one is assigned. |
| OwnerUserId | `Guid` / `uuid` | Required, recommended | supports composite foreign keys that enforce same-owner relationships in the database. |

## 4. Constraints and indexes

The database and application must enforce these rules:

- Primary keys are UUIDs and all foreign keys reference existing rows.
- Profile, category, and period names are required. Expense description is optional.
- `TotalIncome >= 0` and `BudgetAmount >= 0`.
- `SavingsAmount >= 0`; it defaults to `0.00` when the user has not recorded savings.
- `BudgetAmount <= TotalIncome` for every financial period.
- `Expense.Amount > 0`; there is no zero-value expense default.
- `CategoryColor` contains exactly six hexadecimal characters; the default is `FFFFFF`.
- A category belongs to exactly one user, and only that user may select or view it. There is no global/shared category record.
- `Expense.CategoryId` may be null. A null value means “Uncategorized” (“Sin categoría”) in expense views and report groupings; it does not require a Category row.
- `StartDate` is required. `ClosedAt` is null until closure and is set to the current instant when the user closes the period.
- Open periods may be edited. Closed periods and their expenses/budget/savings are read-only and retained as historical records unless the owner deletes their account.
- Each expense has one period, and any selected category must be owned by the same user as that period.
- Income and budget are fields on a period, so each period has at most one of each by construction.
- All reads and writes must be scoped to the authenticated user's identifier.
- Deleting an account cascades to all of that user's categories and financial periods; deleting those periods cascades to their expenses. Category deletion by itself is not specified.

indexes:

- `FinancialPeriod(OwnerUserId, ClosedAt DESC)` for period lists and the most recently closed sheet dashboard query.
- `Expense(FinancialPeriodId, ExpenseDate)` for period detail and reporting.
- `Category(OwnerUserId)` for loading a user's available categories.

## 5. Account deletion and EF Core behavior

Configure cascading foreign keys for `ApplicationUser -> Category`, `ApplicationUser -> FinancialPeriod`, and `FinancialPeriod -> Expense`, so deleting an account removes all associated financial data. Keep `Category -> Expense` restrictive: categories are not independently deleted by an SRS-defined workflow, while account deletion removes expenses through their owning periods. EF Core account-deletion use cases and PostgreSQL foreign-key behavior must agree; the operation must not leave orphaned records.

Closed-period immutability applies to normal user operations. The explicit account-deletion operation is allowed to remove closed periods and their related records.

## 6. Related documents

- [Entity model diagram](FinCoTrack_DataBase_Design.svg)
- [Software Requirements Specification](../../requirements/FinCoTrack_SRS_v1.md)
- [Application Architecture](../../architecture/FinCoTrack_Architecture_v1.md)
