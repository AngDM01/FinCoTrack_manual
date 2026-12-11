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

FinCoTrack is a simple personal finance web application. An authenticated user records income, allocates part of that income to a budget, tracks categorized expenses, closes a named financial Period, and reviews reports and a dashboard.

### 1.2 Problem Addressed

People need a straightforward way to see how much money is available, how much they have planned to spend, and how much they have actually spent during a chosen period.

### 1.3 General Objective

Provide users with a simple, private way to organize personal income and expenses by named financial periods and understand their finances through reports and a dashboard.

### 1.4 Specific Objectives

- Let users create and manage named financial sheets with start and optional end dates.
- Record the total income available and the amount allocated to a budget for each sheet.
- Record expenses, optionally assigning a category such as food or indebtedness.
- Close a sheet and preserve its final date and financial information.
- Provide reports with financial data and visualizations.
- Show dashboard data from the user's most recently closed sheet.

---

## 2. System Scope

### 2.1 In Scope

| Area | Scope |
|---|---|
| Users | Registration, authentication, and private per-user financial data |
| Financial sheets | Create, name, view, edit while open, and close a sheet with a start date and optional end date |
| Income and budget | Record total available income and the portion allocated to planned spending |
| Expenses | Record expenses against a sheet and optionally assign an expense category |
| Reports | Present financial figures and charts for the user's sheets and expenses |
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
| Registered User | Person who uses the system to manage personal finances and their own financial sheets. |
| Administrator | Person responsible for maintaining the system and managing user accounts; access to personal financial data must be restricted to what is operationally necessary. |

All financial information must belong to an authenticated user and remain isolated from other users.

---

## 4. Functional Requirements

| ID | Category | Requirement |
|---|---|---|
| FR-01 | Users | The system shall allow a person to register and authenticate as a user. |
| FR-02 | Data privacy | The system shall allow an authenticated user to access only that user's financial sheets, income, budgets, expenses, categories, and reports. |
| FR-03 | Financial sheets | The system shall allow a user to create a financial sheet with a user-provided name and required start date. |
| FR-04 | Financial sheets | The system shall allow a sheet to have an optional final date. A sheet without a final date is open. |
| FR-05 | Financial sheets | The system shall allow a user to close an open sheet. On closure, the system shall set its final date and time to the current date and time in the configured system timezone. |
| FR-06 | Financial sheets | The system shall show the sheet name, start date, final date when present, and open or closed status. |
| FR-07 | Income | The system shall allow a user to record or update the total income available for an open sheet. |
| FR-08 | Budget | The system shall allow a user to record or update the budget amount allocated from the sheet's income. |
| FR-09 | Expenses | The system shall allow a user to record expenses against an open sheet, including amount and date, and optionally a description. |
| FR-10 | Categories | The system shall allow an expense to have an expense category, including categories such as food and indebtedness. The user shall be able to select an available category. |
| FR-11 | Expense review | The system shall show a sheet's expenses and calculated total expenses, remaining budget, and unallocated income. |
| FR-12 | Reports | The system shall provide reports with financial figures and charts based on the authenticated user's recorded sheets and expenses. |
| FR-13 | Dashboard | The dashboard shall show data from the authenticated user's most recently closed sheet. |
| FR-14 | Dashboard | If the user has no closed sheet, the dashboard shall communicate that there is no closed-sheet data to display. |
| FR-15 | Closed sheets | The system shall preserve a closed sheet and its financial records as a historical record. |

---

## 5. Non-Functional Requirements

| ID | Category | Requirement |
|---|---|---|
| NFR-01 | Security | The system shall require authentication before showing or changing personal financial data. |
| NFR-02 | Privacy | Every read and write of financial data shall enforce ownership by the authenticated user. |
| NFR-03 | Accuracy | Financial amounts and calculations shall use decimal-safe precision and rounding rules. |
| NFR-04 | Usability | The main sheet and dashboard views shall label income, budget, expenses, remaining budget, and unallocated income distinctly. |
| NFR-05 | Time handling | Stored and displayed dates and times shall follow the configured `America/Costa_Rica` timezone convention. |

---

## 6. Business Constraints

- Income, budget, and expense amounts must be zero or greater; an expense transaction must be greater than zero.
- A budget must not exceed the sheet's total income.
- Expenses may exceed the configured budget. The remaining budget may therefore be negative.
- Expenses are subtracted from the budget, not directly from the income figure.
- Unallocated income is the portion of income not assigned to the budget.
- Every financial sheet and transaction must belong to one authenticated user.
- A sheet must have a name and start date. Its final date is optional until closure.
- Closing a sheet sets its final date and time to the closure moment.
- A closed sheet is read-only and retained for historical reports and dashboard use.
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

---

## 8. Feature Prioritization

MoSCoW will be used to prioritize MVP functionality.

| Category | Features |
|---|---|
| Must Have | User registration and authentication, private financial sheets, sheet naming and dates, income and budget, expense recording and categories, manual sheet closure, reports with basic charts and figures, dashboard for the most recently closed sheet |
| Should Have | Report filters and comparisons between sheets, report export, budget alerts |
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
