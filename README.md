# Mal3ab

Pitch booking platform. ASP.NET Core Web API on **.NET 9**, Clean Architecture, SQL Server.

## Structure

```
Mal3ab/
├── src/
│   ├── Mal3ab.Domain          Entities, enums, business rules. Depends on nothing.
│   ├── Mal3ab.Application     Use cases (Features), validators, behaviors, interfaces.
│   ├── Mal3ab.Infrastructure  EF Core (SQL Server), Identity, external services.
│   └── Mal3ab.Api             Controllers, middleware. Composition root.
└── tests/
    └── Mal3ab.UnitTests
```

Dependencies point inward only:

```
Api -> Infrastructure -> Application -> Domain
```

## Run

1. Open `Mal3ab.sln` in Visual Studio 2022 (17.12 or newer) with the .NET 9 SDK.
2. Set `Mal3ab.Api` as the startup project and press F5. Swagger opens automatically.

## Where things go

| Folder | Put here |
|---|---|
| `Domain/Entities` | `Venue`, `Pitch`, `Booking`, ... |
| `Domain/Enums` | `BookingStatus`, ... |
| `Application/Features/<Name>/Commands` and `/Queries` | one request + handler + validator per use case |
| `Application/Common/Interfaces` | `IApplicationDbContext`, ... |
| `Infrastructure/Persistence` | `ApplicationDbContext`, `Configurations/`, `Migrations/` |
| `Api/Controllers` | thin controllers that only send requests |
