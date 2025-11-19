# CAP Index – Survey Tool API & Frontend

## Overview

This project implements a Survey Tool that supports

- Creation and management of surveys with conditional questions

- Weighted answers used for scoring

- A RESTful API built with C# / .NET using EF Core InMemory

- A React + TypeScript frontend that consumes the API

- Dynamic visibility logic and computed scores

- Tests for the backend API

## Architecture Overview

### ERD (Entity Relationship Diagram)
    Survey (1) ──── (Many) Question

    Question (1) ──── (Many) AnswerOptions

    Survey (1) ──── (Many) Response

    Response (1) ──── (Many) AnswerResponse

    Question ──── (self) Parent Question

### Entities
    Survey ->	Collection of related questions
    Question ->	May depend on a parent question’s answer
    AnswerOption ->	Represents possible responses and includes a weight
    Response ->	A user’s submission for a survey
    AnswerResponse -> 	Stores a user’s selected answers or free text

### Technologies Used

    Backend:	C#, .NET, EF Core InMemory, Swagger (OpenAPI)
    Frontend:	React 18, TypeScript, React Query, Axios
    Testing:	xUnit for backend

## Backend Implementation
### Key Features

    - Create, read, update, delete surveys
    - Conditional question visibility
    - Weighted answers and computed scores
    - EF Core In-Memory database
    - Swagger / OpenAPI documentation

## Running the API Backend

1. Prerequisites

    .NET

    (Optional) VS Code or Visual Studio

2. Run

    cd SurveyTool.API

    dotnet run

This launches the API on http://localhost:5000

Swagger UI available at: http://localhost:5000/swagger

### Seeding Data

The in-memory database is seeded with a sample “Employee Feedback” survey:

### Scoring

Each AnswerOption has a weight.

Upon submission, each selected option adds its weight to the total weight.

TotalScore = Sum of all of the weights of selected answers

### Conditional Logic

Question.parentQuestionId and visibilityAnswerId define dependency.

Child questions are shown only if the parent’s selected answer ID matches visibilityAnswerId.

## Unit Tests

    ScoringServiceTests.cs:	 Validates scoring sum logic
    ResponseValidationTests.cs:	 Validates conditional visibility logic

Run backend tests:
dotnet test

## Frontend Implementation
### Key Features

- Fetches survey data from backend
- Renders questions dynamically
- Enforces conditional visibility in UI
- Submits responses to API and shows score

Running the Frontend
1. Prerequisites

    Node 18 + npm or yarn

2. Install and Run
    npm install
    npm run dev

Visit the app at: http://localhost:5173

Ensure the backend API runs on http://localhost:5000.

### UI Workflow

The frontend loads the seeded survey (Survey ID = 1).

Displays questions dynamically.

Conditional logic hides follow-up questions until triggered.

Submits answers to API backend Responses endpoint.

Displays the total computed score.

## Architectural Decisions
### Clean Architecture Principles
    Domain:	Core entities + business logic (no external dependencies)
    Infrastructure:	EF Core setup + repositories
    API:  Presentation layer (controllers/endpoints)
    Frontend:  Consumes API, handles conditional rendering

This separation ensures:

    High testability through services isolated from data access

    Maintainability by replacing storage without touching domain logic

    Simplicity in using in-memory, minimal API approach

## Conditional Questions and Workflows
### How It Works

Each question may specify
- parentQuestionId → its dependency
- visibilityAnswerId → the triggering answer

The frontend checks current responses before rendering a question.

The backend validates that only visible questions are included in a submission.

Both layers share consistent visibility logic.

## Scoring Logic

Backend computes scores using ScoringService.CalculateScore(response).

Weights are defined per answer option.

Total = sum of all selected weights.
| Question  | Selected Answer | Weight        |
| --------- | --------------- | ------------- |
| Q1        | Yes             | 10            |
| Q2        | (Skipped)       | 0             |
| **Total** |                 | **10 points** |

## Error Handling & Validation
- Backend checks that survey and question IDs exist.

- Invalid submissions return HTTP 400 with a descriptive message.

- Empty or malformed responses are rejected.

## Assumptions
- Authentication/authorization not required.

- Single seeded survey is sufficient for POC.

- Persistence beyond runtime not required (in-memory).

- Scores computed as sum of weights.

- Conditional visibility is one level deep (child questions only).

## How to Run Everything
1. Start Backend
    cd SurveyTool.API
    dotnet run

    Runs on → http://localhost:5000

2. Start Frontend
    cd survey-frontend
    npm run dev

    Runs on → http://localhost:5173

3. Test the App

    - Open frontend in browser.

    - Answer the questions.

    - Submit the answers to the questions

    - View the total computed score.