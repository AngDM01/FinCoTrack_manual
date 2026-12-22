# FinCoTrack

FinCoTrack is a personal finance management system focused on simple budgeting by named financial sheets.

## Architecture

The system is built using a modular architecture, allowing for easy expansion and maintenance. It consists of the following components:

- **Frontend**: A user-friendly interface built with Vue 3, providing an intuitive experience for users to manage their finances.
- **Backend**: A RESTful API built with ASP.NET 10 Core, handling data processing and business logic.
- **Database**: A PostgreSQL database for storing user data, financial periods, and expenses.

The docs folder contains detailed documentation on the system's architecture, including diagrams, explanations of each component and other relevant information.

## Coding Standards

* All functions and variables should use camelCase naming conventions. `exampleVariableName`, `exampleFunctionName()`, `exampleFileName.vue`.
* Classes, files and database tables should use PascalCase naming conventions. `ExampleClassName` `ExampleFileName`.
* URLs should use kebab-case naming conventions. `example-url-name`.
* Constants should use UPPER_SNAKE_CASE naming conventions. `EXAMPLE_CONSTANT_NAME`.
* Indentation 2 Tabs.
* Line length 120 characters.

## Versioning Control (Git Workflow)

The workflow follows a branching scheme organized by features and sprints.

* **Branches:**
  * `main`: The main branch, always contains the latest stable release.
  * `develop`: The development branch, where new features are integrated and tested before merging into `main`.
  * `feature/<issue-name>`: For developing new features.

* **Pull Requests:**
  * All changes must be submitted through pull requests.
  * Pull requests must include a description.
  * Pull requests must include corresponding user stories.
  * Pull requests must include passed tests.

## Requirements

* **Frontend**: Vue 3, Vue Router, Pinia, Vite.
* **Backend**: ASP.NET 10 Core, Entity Framework Core, PostgreSQL.

## EPICs

Based on US doc, an **EPIC** must follow the next format:
* Epic prefix: `EP`.
* Epic description code (3 letters).
* Epic number (3 digits).
* Example: `EP-FPM-001` - FPM from Financial Periods Management.

## User Stories

Based on US doc, a **User Story** must follow the next format:
* User Story prefix: `US`.
* User Story number (3 digits).
* Brief description of the User Story.
* Example: `US-001 Register and authenticate users`

### User Story Format

```
As a [type of user]  
I want to [perform an action]  
So that [specific goal or benefit]
```
### Acceptance Criteria

Each user story should have clearly defined acceptance criteria written in Gherkin format to specify the conditions for success. This ensures that the story is testable and meets the requirements.

**Format:**

```
Given [Initial context]
When [Action performed]
Then [Expected outcome]
```

**Guidelines:**

* Include both positive and negative test cases.
* Be specific and define clear outcomes and conditions.
* Follow the "Given-When-Then" format.

### Artifacts

* **User Story Document**: The user story must be documented in the user story document and included in the kanban project.
* **Prototype**: A prototype must be created for each user story, demonstrating the expected functionality and user interface. The prototype should be included in the user story document and linked to the corresponding user story in the kanban project.
* **SQL Scripts**: SQL scripts must be created for each user story that requires database changes. These scripts should be referenced in the user story document and uploaded in the scripts folder.
