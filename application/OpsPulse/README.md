# OpsPulse

**Real-Time Incident & Change Orchestration Platform**

OpsPulse is a full-stack incident management proof of concept designed to demonstrate incident lifecycle management, event ingestion and correlation, real-time incident updates, service health visibility, and asynchronous event processing.

The project demonstrates a full-stack implementation using ASP.NET Core, React, TypeScript, SQL Server, Entity Framework Core and SignalR.

---

## Features

- Incident dashboard with summary metrics
- Incident creation and retrieval
- Incident filtering and search
- Incident lifecycle management
  - Acknowledge
  - Investigate
  - Resolve
  - Reopen
- Incident assignment
- Event ingestion and correlation
- Correlated event occurrence tracking
- Incident activity history
- SLA tracking
- Service health overview derived from active incidents
- Real-time updates using SignalR
- Transactional outbox pattern with background processing
- API documentation using Swagger

---

## Architecture

OpsPulse follows a modular monolith architecture with a layered backend structure.

### Architecture flow

React Frontend → ASP.NET Core API → Application Layer → Domain Layer → SQL Server

Asynchronous notification flow:

Database Outbox → Background Worker → SignalR Hub → React Frontend

### Backend layers

**OpsPulse.Api**
- HTTP API endpoints
- Request contracts
- SignalR hub
- Background processing
- Application configuration

**OpsPulse.Application**
- Use-case handlers
- CQRS-style commands and queries
- Application abstractions
- DTOs and mapping

**OpsPulse.Domain**
- Incident entities
- Incident activity entities
- Outbox entities
- Status and severity enums
- Domain rules and lifecycle behaviour

**OpsPulse.Infrastructure**
- EF Core database implementation
- SQL Server persistence
- Entity configurations
- Database migrations
- Dependency injection

---

## Technology Stack

### Backend

- .NET 10
- C# 14
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server / LocalDB
- SignalR
- Swagger / Swashbuckle

### Frontend

- React
- TypeScript
- Vite
- Axios
- Microsoft SignalR client

### Testing

- xUnit
- Domain unit tests

---

## Project Structure

```text
OpsPulse/
├── backend/
│   ├── OpsPulse.Api/
│   │   ├── BackgroundServices/
│   │   ├── Contracts/
│   │   ├── Controllers/
│   │   ├── Hubs/
│   │   └── Program.cs
│   │
│   ├── OpsPulse.Application/
│   │   ├── Abstractions/
│   │   └── Features/
│   │
│   ├── OpsPulse.Domain/
│   │   ├── Entities/
│   │   ├── Enums/
│   │   └── Exceptions/
│   │
│   └── OpsPulse.Infrastructure/
│       ├── Persistence/
│       │   ├── Configurations/
│       │   └── Migrations/
│       └── DependencyInjection.cs
│
├── frontend/
│   └── src/
│       ├── components/
│       ├── hooks/
│       ├── pages/
│       ├── services/
│       ├── types/
│       └── utils/
│
└── tests/
    └── OpsPulse.Tests/
        └── Domain/
```

---

## Core Concepts

### Incident lifecycle

Incidents are managed through a defined lifecycle:

`Open → Acknowledged → Investigating → Resolved`

Resolved incidents can be reopened when necessary.

### Event correlation

Incoming events are evaluated using service and fingerprint information to identify matching active incidents.

When a matching active incident exists, the event is correlated with it rather than creating a duplicate incident. Correlated events update occurrence tracking and incident information.

### Incident activities

Incident actions and relevant updates are recorded as activities, providing an event history associated with each incident.

### SLA tracking

Incidents are assigned SLA deadlines based on severity.

### Service health

Service health is derived from active incidents associated with each service.

This POC does not use independent infrastructure telemetry to determine service health.

### Transactional outbox

Incident-related change events are persisted using an outbox mechanism.

A background processor handles pending outbox messages and broadcasts incident updates through SignalR.

### Real-time updates

SignalR enables the frontend to receive incident updates without relying exclusively on manual refreshes.

---

## API

Swagger documentation is available when the API is running:

```text
http://localhost:5000/swagger
```

The API includes endpoints for:

- Incident creation
- Incident listing and filtering
- Incident retrieval
- Incident acknowledgement
- Incident investigation
- Incident resolution
- Incident reopening
- Incident assignment
- Incident activity retrieval
- Event ingestion

---

## Running the Application

### Prerequisites

- .NET 10 SDK
- Node.js and npm
- SQL Server LocalDB
- Windows environment with LocalDB support

### Backend

Navigate to the API project:

```powershell
cd backend/OpsPulse.Api
```

Run the API:

```powershell
dotnet run
```

The API URL and port are determined by the application launch configuration.

Swagger is available at:

```text
http://localhost:5000/swagger
```

### Frontend

Open a separate terminal:

```powershell
cd frontend
```

Install dependencies:

```powershell
npm install
```

Run the development server:

```powershell
npm run dev
```

The frontend development server is expected to run at:

```text
http://localhost:5173
```

---

## Testing

Run the tests from the repository root:

```powershell
dotnet test
```

The test project contains domain unit tests covering incident behaviour.

---

## Demo Scenarios

### Incident lifecycle demonstration

1. Open the incident dashboard.
2. Select an incident.
3. Acknowledge the incident.
4. Start investigation.
5. Resolve the incident.
6. Reopen the incident.
7. Observe dashboard updates.

### Event correlation demonstration

1. Navigate to Event Playground.
2. Select an event scenario.
3. Run the scenario.
4. Observe event processing.
5. Verify correlation with the existing incident.
6. Observe occurrence count updates and real-time dashboard changes.

### Service health demonstration

1. Navigate to Services.
2. Observe service health classifications.
3. Compare health classifications with active incidents.
4. Resolve an incident and observe the derived health state.

---

## Scope

OpsPulse is a technical demonstration and proof of concept.

It demonstrates full-stack development, layered architecture, incident domain modelling, event correlation, persistence, asynchronous processing and real-time communication.

Service health is derived from incident data rather than live infrastructure monitoring.

The application is not intended to represent a production-ready incident management platform.

---

## Future Considerations

Potential production enhancements could include:

- Authentication and authorization
- Integration with external monitoring platforms
- Distributed deployment
- Advanced alerting and notification mechanisms
- Dedicated telemetry-based service health monitoring
- More extensive integration and performance testing
