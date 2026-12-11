# FinCoTrack

### Personal Finance Management System

`Web Application`

---

**Document:** Software Requirements Specification (SRS)

**Version:** 1.0

**Developed by:** Ángel Mena Coudin

---

## 1. General Overview

### 1.1 Description

FinCoTrack is a simple personal finance web application. An authenticated user records income, allocates part of that income to a budget, tracks expenses with user-created categories when desired, records savings for a period, closes a named Financial Period, and reviews reports and a dashboard.

### 1.2 Problem Addressed

People need a straightforward way to see how much money is available, how much they have planned to spend, and how much they have actually spent during a chosen period.

### 1.3 General Objective

Provide users with a simple, private way to organize personal income and expenses by named Financial Periods and understand their finances through reports and a dashboard.

### 1.4 Specific Objectives

- Let users create and manage named Financial Periods with start and optional end dates.
- Record the total income available and the amount allocated to a budget for each sheet.
- Let each user create private expense categories and optionally assign one to an expense.
- Record a savings amount for a Financial Period.
- Allow a user to delete their account and all associated financial data.
- Close a sheet and preserve its final date and financial information.
- Provide reports with financial data and visualizations.
- Show dashboard data from the user's most recently closed sheet.

---

## 2. System Scope

### 2.1 In Scope

| Area | Scope |
|---|---|
| Users | Registration, authentication, private per-user financial data, and account deletion with associated data removal |
| Financial periods | Create, name, view, edit while open, record income, budget, and savings, and close a sheet with a start date and optional end date |
| Income and budget | Record total available income and the portion allocated to planned spending |
| Categories | Create categories private to the authenticated user |
| Expenses | Record expenses against a sheet and optionally assign one of the user's categories; uncategorized expenses are treated as “Uncategorized” |
| Reports | Present financial figures and charts for the user's periods and expenses |
| Dashboard | Present data from the user's most recently closed sheet |

### 2.2 Out of Scope for the First Version

- Bank or payment-provider integrations and automatic transaction imports.
- Shared accounts, business accounting, and multi-currency conversion.
- Native mobile applications.
- AI-generated financial advice or automatic expense categorization.
- Automatic sheet closure.

---

## 3. User Identification

| Actor | Description |
|---|---|
| Registered User | Person who uses the system to manage personal finances and their own financial periods. |
| Administrator | Person responsible for maintaining the system and managing user accounts; access to personal financial data must be restricted to what is operationally necessary. |

All financial information must belong to an authenticated user and remain isolated from other users.

---

## 4. Functional Requirements

| ID | Category | Requirement |
|---|---|---|
| FR-01 | Users | The system shall allow a person to register and authenticate as a user. |
| FR-02 | Data privacy | The system shall allow an authenticated user to access only that user's financial periods, income, budgets, expenses, categories, and reports. |
| FR-03 | Financial periods | The system shall allow a user to create a financial period with a user-provided name and required start date. |
| FR-04 | Financial periods | The system shall allow a sheet to have an optional final date. A sheet without a final date is open. |
| FR-05 | Financial periods | The system shall allow a user to close an open sheet. On closure, the system shall set its final date and time to the current date and time in the configured system timezone. |
| FR-06 | Financial periods | The system shall show the sheet name, start date, final date when present, and open or closed status. |
| FR-07 | Income | The system shall allow a user to record or update the total income available for an open sheet. |
| FR-08 | Budget | The system shall allow a user to record or update the budget amount allocated from the sheet's income. |
| FR-09 | Expenses | The system shall allow a user to record expenses against an open sheet, including amount and date, and optionally a description. |
| FR-10 | Categories | The system shall allow a user to create any number of categories. A category shall be available only to the user who created it. |
| FR-11 | Categories and expenses | The system shall allow the user to optionally assign one of that user's categories to an expense. A null category shall be treated and displayed as “Uncategorized” (“Sin categoría”) in expense review and reports. |
| FR-12 | Expense review | The system shall show a sheet's expenses and calculated total expenses, remaining budget, unallocated income, and recorded savings amount. |
| FR-13 | Reports | The system shall provide reports with financial figures and charts based on the authenticated user's recorded periods and expenses. |
| FR-14 | Dashboard | The dashboard shall show data from the authenticated user's most recently closed sheet. |
| FR-15 | Dashboard | If the user has no closed sheet, the dashboard shall communicate that there is no closed-sheet data to display. |
| FR-16 | Closed periods | The system shall preserve a closed sheet and its financial records as a historical record unless the owner deletes their account. |
| FR-17 | Financial periods | The system shall allow a user to view a list of that user's periods, identify each as open or closed, and open a selected sheet's details. |
| FR-18 | Reports | For a selected sheet, reports shall show total income, budget, total expenses, remaining budget, unallocated income, and recorded savings amount, and provide an expense breakdown by category, including an “Uncategorized” group when needed. |
| FR-19 | Input validation | The system shall reject an expense amount that is zero or negative, an income, budget, or savings amount that is negative, and a budget greater than the sheet's income. It shall explain which value must be corrected and shall not save the invalid change. |
| FR-20 | Savings | The system shall allow a user to record or update the savings amount for an open period. If no savings amount is recorded, it shall be zero. |
| FR-21 | Account deletion | The system shall allow a user to delete their account. Deletion shall remove the user's authentication/profile record, categories, Financial Periods, and all expenses belonging to those periods. The system shall require explicit confirmation before completing this deletion. |

---

## 5. Non-Functional Requirements

| ID | Category | Requirement |
|---|---|---|
| NFR-01 | Security | The system shall require authentication before showing or changing personal financial data. |
| NFR-02 | Privacy | Every read and write of financial data shall enforce ownership by the authenticated user. |
| NFR-03 | Accuracy | Financial amounts and calculations shall use decimal-safe precision and rounding rules. |
| NFR-04 | Usability | The sheet, report, and dashboard views shall use distinct, consistent labels for income, budget, expenses, remaining budget, unallocated income, and savings. |
| NFR-05 | Time handling | Stored and displayed dates and times shall follow the configured `America/Costa_Rica` timezone convention. |
| NFR-06 | Error handling | When the system rejects invalid input, it shall identify the affected field and explain how to correct it without reporting the change as saved. |
| NFR-07 | Accessibility | Core actions for managing periods, expenses, categories, and accounts shall be operable by keyboard. Form controls shall have programmatic labels, and charts shall have a text or tabular equivalent so their data is not conveyed by color alone. |
| NFR-08 | Performance (proposed MVP target) | Under a load of up to 25 concurrent authenticated users, 95% of sheet detail, dashboard, and report read requests shall complete within 2 seconds, excluding client network latency. Validate this target against the chosen deployment before release. |

---

## 6. Business Constraints

- Income, budget, and savings amounts must be zero or greater; an expense transaction must be greater than zero.
- A budget must not exceed the sheet's total income.
- Expenses may exceed the configured budget. The remaining budget may therefore be negative.
- Expenses are subtracted from the budget, not directly from the income figure.
- Unallocated income is the portion of income not assigned to the budget.
- A period's savings amount is a separately recorded value. It is not an expense and does not change the total income, budget, total expenses, remaining budget, or unallocated income calculations.
- Categories are user-created and belong only to their creator; categories are not shared between users.
- An expense with a null category is considered “Uncategorized” (“Sin categoría”).
- Every Financial Period and expense must belong to one authenticated user.
- A sheet must have a name and start date. Its final date is optional until closure.
- Closing a sheet sets its final date and time to the closure moment.
- A closed sheet is read-only and retained for historical reports and dashboard use.
- Deleting a user account deletes that user's profile/authentication record, categories, Financial Periods, and expenses. This account deletion is the exception to historical retention of closed sheets.
- A sheet's income and budget may be changed only while the sheet is open.
- A new or modified budget must not exceed the income recorded for that sheet.
- Financial calculations must be performed by the backend from persisted records.
- Financial dates and times must follow the `America/Costa_Rica` timezone convention.

---

## 7. Financial Calculations

All financial calculations shall be performed by the backend using persisted values for the selected sheet.

### 7.1 Total Expenses

The sum of expense transactions belonging to the sheet.

$$
\text{Total Expenses} = \sum \text{Expense Amounts}
$$

### 7.2 Remaining Budget

The amount of the planned budget not yet spent. This value may be negative when expenses exceed the budget.

$$
\text{Remaining Budget} = \text{Budget Amount} - \text{Total Expenses}
$$

### 7.3 Unallocated Income

The income that was not assigned to the budget.

$$
\text{Unallocated Income} = \text{Total Income} - \text{Budget Amount}
$$

### 7.4 Savings Amount

The savings amount is recorded on the Financial Period. It is not calculated from the other financial values and is not included in the formulas above.

---

## 8. Feature Prioritization

MoSCoW will be used to prioritize MVP functionality.

| Category | Features |
|---|---|
| Must Have | User registration, authentication and account deletion with cascade removal, private Financial Periods, sheet naming and dates, income, budget and savings, user-created private categories, expense recording, manual sheet closure, reports with basic charts and figures, dashboard for the most recently closed sheet |
| Should Have | Report filters and comparisons between periods, report export, budget alerts |
| Could Have | Category suggestions, automatic summaries, spending pattern detection |
| Won't Have | Bank integrations, native mobile application, business finances, shared accounts, automatic sheet closure, AI financial assistant |

---

## 9. Requirements Traceability

Each functional requirement shall be associated with one or more user stories, implementation tasks, and automated tests.

| Functional Requirement | User Story | Implementation | Testing |
|---|---|---|---|
| FR-## | US-## | What will be implemented | Unit, Integration, E2E, etc. |

The traceability matrix should be updated whenever implementation tasks or test cases change. All requirements remain associated with the matching business rules and architecture decisions.

To see the real traceability matrix, here [FinCoTrack Traceability Matrix](/docs/requirements/FinCoTrack_Traceability_Matrix.md).
