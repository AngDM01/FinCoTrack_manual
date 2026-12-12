# FinCoTrack

### Personal Finance Management System

`Web Application`

---

**Document:** User Stories

**Version:** 1.0

**Developed by:** Ángel Mena Coudin

---

## 1. Purpose

This document translates the MVP behavior in the [Software Requirements Specification](FinCoTrack_SRS_v1.md) into user stories and verifiable acceptance criteria. The SRS remains the source of truth if a conflict is found.

The application calls these records **Financial Periods** in the requirements and data model.

## 2. Epics

| Epic | Objective | User Stories |
|---|---|---|
| EP-AAM-001 — Account and access management | Allow users to register, authenticate, and remove accounts together with their associated data. | US-001, US-002, US-012 |
| EP-FPM-002 — Financial Period management | Let users create, find, review, edit, close, and preserve their named Financial Periods. | US-003, US-004, US-009 |
| EP-PFP-003 — Period financial planning | Let users record and maintain the income, budget, and savings allocated to an open period. | US-005 |
| EP-EMG-004 — Expense management | Let users classify and record expenses against open periods while preserving per-user privacy. | US-006, US-007 |
| EP-FIR-005 — Financial insights and reporting | Let users review balances, analyze expenses, view reports, and see their latest closed period on the dashboard. | US-008, US-010, US-011 |

## 3. User stories

All stories below are **Must Have** matching the SRS feature prioritization.

### US-001 — Register a user account

**Epic:** EP-AAM-001 — Account and access management

**As a** person who wants to manage my finances,
**I want** to register an account,
**so that** I can create credentials and start using my private financial records.

**Acceptance criteria**

1. Given a person submits valid registration details, when registration succeeds, then an account is created.
2. Given a person submits invalid or incomplete registration details, when registration is attempted, then the system identifies the affected fields and does not create an account.
3. Given a person submits credentials for an already registered account, when registration is attempted, then the system rejects the duplicate account and does not expose existing account data.

**Requirements:** FR-01.

### US-002 — Log in and access private records

**Epic:** EP-AAM-001 — Account and access management

**As a** registered user,
**I want** to authenticate with my credentials,
**so that** I can access my private financial records.

**Acceptance criteria**

1. Given a registered user submits valid credentials, when authentication succeeds, then the user can access authenticated features.
2. Given a user submits invalid credentials, when authentication fails, then the system rejects the login and does not grant access.
3. Given a person is not authenticated, when they try to access or change private financial data, then the system requires authentication and does not reveal that data.

**Requirements:** FR-01, FR-02, NFR-01, NFR-02.

### US-003 — Create, find, and view Financial Periods

**Epic:** EP-FPM-002 — Financial Period management

**As an** authenticated user,  
**I want** to create named Financial Periods and view my periods,  
**so that** I can organize my finances over time.

**Acceptance criteria**

1. Given I am authenticated, when I create a period with a name and start date, then the system saves it as open with no closure timestamp.
2. Given I have periods, when I view my period list, then I see only my periods and each period's name, start date, closure date when present, and open or closed status.
3. Given I select one of my periods, when its details open, then I can review its financial information and expenses.

**Requirements:** FR-02, FR-03, FR-04, FR-06, FR-16, FR-17.

### US-004 — Edit an open Financial Period

**Epic:** EP-FPM-002 — Financial Period management

**As an** authenticated user,

**I want** to edit an open Financial Period,

**so that** I can correct its permitted period details.

**Acceptance criteria**

1. Given one of my periods is open, when I edit its name or other permitted period details, then the changes are saved.
2. Given an open period has invalid edited details, when I submit the changes, then the system identifies the invalid field and does not save the changes.
3. Given a period is closed, when I try to edit it through normal user operations, then the system rejects the change.
4. Given a period is closed, when I view its details, then the period is available as read-only history.

**Requirements:** FR-06, FR-16, FR-17.

### US-005 — Record income, budget, and savings

**Epic:** EP-PFP-003 — Period financial planning

**As an** authenticated user,  
**I want** to record income, allocate a budget, and record savings for an open period,  
**so that** I can see how I have planned my money.

**Acceptance criteria**

1. Given a period is open, when I record or update its income, then the system saves a nonnegative amount.
2. Given a period is open, when I record or update its budget, then the system saves a nonnegative amount that does not exceed the period's income.
3. Given a period is open, when I record or update savings, then the system saves a nonnegative amount; if I have not recorded savings, its value is zero.
4. Given an income, budget, or savings value is negative, or a budget exceeds income, when I submit the change, then the system rejects it, identifies the value to correct, and does not save it.
5. Given savings are recorded, when the system calculates income, budget, expenses, remaining budget, or unallocated income, then savings do not change those values and are not counted as an expense.
6. Given a period is closed, when I try to change its income, budget, or savings, then the system rejects the change.

**Requirements:** FR-07, FR-08, FR-19, FR-20.

### US-006 — Record an expense

**Epic:** EP-EMG-004 — Expense management

**As an** authenticated user,  
**I want** to record a dated expense in an open period,  
**so that** I can track what I have spent.

**Acceptance criteria**

1. Given a period is open, when I submit an expense with a positive amount and date, then the system records it against that period.
2. Given an expense description is provided, when the expense is saved, then the description is recorded; a description may be omitted.
3. Given an expense amount is zero or negative, when I submit it, then the system identifies the amount as invalid and does not save the expense.
4. Given an expense is assigned to a category, when it is saved, then that category belongs to the same user who owns the period.
5. Given expenses exceed the period's budget, when the expenses are saved, then the system allows them and the remaining budget may be negative.
6. Given a period is closed, when I try to record an expense in it, then the system rejects the change.

**Requirements:** FR-02, FR-09, FR-11, FR-19.

### US-007 — Create private expense categories

**Epic:** EP-EMG-004 — Expense management

**As an** authenticated user,  
**I want** to create my own expense categories,  
**so that** I can classify expenses in a way that suits me.

**Acceptance criteria**

1. Given I am authenticated, when I create a category, then it is saved as one of my categories.
2. Given I need additional categories, when I create them, then I can create any number of categories for my account.
3. Given I create categories, when I choose a category for an expense, then only categories I own are available.
4. Given another user owns a category, when I view or try to use it, then the system does not expose or allow me to assign it.
5. Given I have no categories, when I record an expense, then category assignment remains optional.

**Requirements:** FR-02, FR-10, FR-11.

### US-008 — Review period expenses and balances

**Epic:** EP-FIR-005 — Financial insights and reporting

**As an** authenticated user,  
**I want** to review my period's expenses and calculated balances,  
**so that** I can understand how much I have spent and what remains.

**Acceptance criteria**

1. Given I open one of my periods, when its expense review is shown, then I see its expenses, total expenses, remaining budget, unallocated income, and recorded savings.
2. Given a period has expenses, when total expenses are calculated, then the total equals the sum of its persisted expense amounts.
3. Given a period has a budget and expenses, when remaining budget is calculated, then it equals budget minus total expenses and may be negative.
4. Given a period has income and a budget, when unallocated income is calculated, then it equals total income minus budget.
5. Given an expense has no category, when it appears in expense review, then its category is shown as “Uncategorized” (“Sin categoría”).

**Requirements:** FR-11, FR-12.

### US-009 — Close and preserve a Financial Period

**Epic:** EP-FPM-002 — Financial Period management

**As an** authenticated user,  
**I want** to close an open period,  
**so that** I can preserve its final financial information as history.

**Acceptance criteria**

1. Given one of my periods is open, when I close it, then the system sets its closure timestamp to the current time using the configured `America/Costa_Rica` convention.
2. Given the period has been closed, when I view it, then it is marked closed and its closure date and time are shown.
3. Given the period has been closed, when I try to edit it or its expenses through normal user operations, then the system rejects the change.
4. Given a period is closed, when I view historical records or reports, then the period and its financial records remain available unless I delete my account.

**Requirements:** FR-05, FR-06, FR-16, NFR-05.

### US-010 — View financial reports

**Epic:** EP-FIR-005 — Financial insights and reporting

**As an** authenticated user,  
**I want** to view reports for my periods and expenses,  
**so that** I can understand and compare my recorded finances.

**Acceptance criteria**

1. Given I request reports, when the system returns them, then they are based only on my persisted periods and expenses.
2. Given I select a period for a report, when its figures are shown, then I see total income, budget, total expenses, remaining budget, unallocated income, and recorded savings.
3. Given a period has categorized and/or uncategorized expenses, when its category breakdown is shown, then the amounts are grouped by category and unassigned expenses appear as “Uncategorized” (“Sin categoría”).
4. Given report charts are displayed, when a user cannot distinguish their values by color, then equivalent text or tabular data is available.
5. Given financial figures are calculated, when they are displayed, then the backend derives them from persisted values using decimal-safe arithmetic.

**Requirements:** FR-02, FR-13, FR-18, NFR-02, NFR-03, NFR-07.

### US-011 — View the latest closed period on the dashboard

**Epic:** EP-FIR-005 — Financial insights and reporting

**As an** authenticated user,  
**I want** my dashboard to show my most recently closed period,  
**so that** I can quickly review my latest completed financial period.

**Acceptance criteria**

1. Given I have one or more closed periods, when I open the dashboard, then it shows data from my most recently closed period, including its recorded savings amount.
2. Given I have no closed periods, when I open the dashboard, then it explains that there is no closed-period data to display.
3. Given another user has a more recently closed period, when I open my dashboard, then that period and its data are not shown.
4. Given dashboard figures are displayed, when they are calculated, then they use persisted data and decimal-safe arithmetic.

**Requirements:** FR-02, FR-14, FR-15, NFR-02, NFR-03.

### US-012 — Delete my account and associated data

**Epic:** EP-AAM-001 — Account and access management

**As an** authenticated user,  
**I want** to delete my account after an explicit confirmation,  
**so that** my account and associated personal financial data are removed.

**Acceptance criteria**

1. Given I request account deletion, when the system presents the action, then it explains that my profile/authentication record, categories, periods, and expenses will be removed and requires explicit confirmation.
2. Given I do not confirm, when I leave or cancel the deletion flow, then my account and data remain unchanged.
3. Given I explicitly confirm, when deletion completes, then my account/profile, categories, periods, and all expenses belonging to those periods are deleted.
4. Given my account has been deleted, when the deletion has completed, then its associated financial data is no longer available.

**Requirements:** FR-21.

## 4. Cross-cutting acceptance expectations

These expectations apply to all stories involving the relevant functionality:

- Every read and write of financial data is scoped to the authenticated user's identity; a client-supplied owner identifier is not trusted.
- Financial calculations are performed by the backend from persisted records and use decimal-safe precision.
- Dates and times follow the configured `America/Costa_Rica` convention.
- Invalid input produces a field-specific, actionable error and is not reported as saved.
- Income, budget, expenses, remaining budget, unallocated income, and savings use distinct, consistent labels.
- Core period, expense, category, and account actions are keyboard-operable; form controls have programmatic labels.
- Under the proposed MVP target, 95% of period-detail, dashboard, and report read requests complete within 2 seconds for up to 25 concurrent authenticated users, excluding client network latency. Validate this against the deployment before release.

## 5. Requirements traceability

| Epic | User Story | Functional requirements |
|---|---|---|
| EP-AAM-001 — Account and access management | US-001 | FR-01 |
| EP-AAM-001 — Account and access management | US-002 | FR-01, FR-02, NFR-01, NFR-02 |
| EP-AAM-001 — Account and access management | US-012 | FR-21 |
| EP-FPM-002 — Financial Period management | US-003 | FR-02, FR-03, FR-04, FR-06, FR-16, FR-17 |
| EP-FPM-002 — Financial Period management | US-004 | FR-06, FR-16, FR-17 |
| EP-FPM-002 — Financial Period management | US-009 | FR-05, FR-06, FR-16 |
| EP-PFP-003 — Period financial planning | US-005 | FR-07, FR-08, FR-19, FR-20 |
| EP-EMG-004 — Expense management | US-006 | FR-02, FR-09, FR-11, FR-19 |
| EP-EMG-004 — Expense management | US-007 | FR-02, FR-10, FR-11 |
| EP-FIR-005 — Financial insights and reporting | US-008 | FR-11, FR-12 |
| EP-FIR-005 — Financial insights and reporting | US-010 | FR-02, FR-13, FR-18 |
| EP-FIR-005 — Financial insights and reporting | US-011 | FR-02, FR-14, FR-15 |
