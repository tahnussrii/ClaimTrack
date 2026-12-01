# ClaimTrack

A full-stack claims management platform for claim submission, tracking, assessment and resolution.
This project was developed for the Chubb APAC Young Graduate Program (Full-stack Developer) take-home assessment.

## Overview

ClaimTrack provides a platform for claimants and claims staff to manage the claims process.

Claimants can:
- Submit a new claim with incident and financial information.
- Track their claim using their claim number and email address.
- View their current claim status.
- View additional-information requests from claims staff.
- Submit responses to additional-information requests.

Claims staff can:
- View incoming claims.
- Assign claims to officers.
- Update claim statuses.
- Request additional information from claimants.
- View the history of information requests and responses.
- Monitor officer workloads and claim performance.

The dashboard also provides an overview of outstanding claims and estimated liability exposure.

## Technologies Used

### Backend
- C#
- ASP.NET Core Web API
- Entity Framework Core
- Swagger

### Frontend
- Angular
- TypeScript
- HTML
- CSS

## Application Structure

The project consists of two main parts:

- `ClaimTrack.Api` – ASP.NET Core backend that handles API requests, business logic and database operations.
- `claimtrack-frontend` – Angular application used by claimants and claims staff.

Both user types access the same Angular application through separate portal interfaces.

## Application Architecture

The Angular frontend communicates with the ASP.NET Core backend through REST APIs over HTTP.

The backend handles validation, claim processing and database operations using Entity Framework Core and SQLite.

SQLite is used to store claims, claims officers and additional-information requests.

## Running the Application Locally

### Prerequisites

Install the following:
- .NET SDK
- Node.js and npm
- Angular CLI is not required globally because the project can use its local Angular CLI through `npx`.

### 1. Run the Backend

Open a terminal and navigate to the backend folder:

```powershell
cd ClaimTrack.Api
```

Run the application:

```powershell
dotnet run
```

The API runs at:

```text
http://localhost:5201
```

Swagger API documentation is available at:

```text
http://localhost:5201/swagger/index.html
```

### 2. Run the Frontend

Open another terminal and navigate to the frontend folder:

```powershell
cd claimtrack-frontend
```

Install the dependencies:

```powershell
npm install
```

Start the Angular application:

```powershell
npx ng serve
```

Open the application in your browser:

```text
http://localhost:4200
```

Both the backend and frontend terminals must remain running while using the application.

## Main API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Claim` | Retrieve all claims |
| GET | `/api/Claim/{id}` | Retrieve a claim |
| POST | `/api/Claim` | Submit a new claim |
| PUT | `/api/Claim/{id}/status` | Update claim status |
| PUT | `/api/Claim/{id}/assign` | Assign a claim to an officer |
| GET | `/api/Claim/unassigned` | Retrieve unassigned claims |
| GET | `/api/Claim/workload` | Retrieve officer workload and performance counts |
| GET | `/api/Claim/liability` | Retrieve outstanding liability information |
| GET | `/api/Claim/track` | Track a claim using claim number and email |
| GET | `/api/ClaimsOfficer` | Retrieve claims officers |
| POST | `/api/ClaimsOfficer` | Create a claims officer |
| POST | `/api/AdditionalInformation` | Request additional information |
| GET | `/api/AdditionalInformation/claim/{claimId}` | Retrieve information requests for a claim |
| PUT | `/api/AdditionalInformation/{id}/response` | Submit a claimant response |

## Design Decisions

### Backend Structure

I used one ASP.NET Core Web API rather than splitting the backend into multiple services. The current application has a manageable number of features, so a single backend keeps development and maintenance simpler.

### REST/HTTP Communication

REST/HTTP is used for communication between Angular and the backend. Claim submission, tracking, assignment and status updates require an immediate response to the user.

Kafka was not implemented because the current assessment scope does not require a separate asynchronous event-processing workflow. It could be considered in the future for features such as notifications or external integrations.

### Database

SQLite was selected because it is lightweight and suitable for local development. Entity Framework Core is used to manage database operations and migrations.

### Market-Based Assignment

Claims can only be assigned to active officers from the same market. This helps keep claim assignments within the correct market.

### Liability Exposure

Outstanding claims are claims that have not been settled or rejected. Claimed amounts are grouped by currency and market to avoid adding amounts in different currencies without exchange-rate conversion.

## Current Limitations

- The portal selection is for demonstration purposes and does not provide real authentication or role-based access control.
- SQLite is used for local development rather than a production database.
- Liability exposure uses the claimed amount as an estimate, not the final settlement amount.
- Currency conversion is not implemented.
- Kafka and external notification services are not implemented.
- The application is intended to run locally and is not publicly hosted.

## AI Working Journal

`AI_WORKING_JOURNAL.md` contains notes about how AI was used during development, the suggestions I accepted and the decisions I made while building the application.