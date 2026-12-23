# Architecture

The project uses a pragmatic version of **Clean Architecture** with four layers. Each layer is a separate .NET project.

## Layers

```mermaid
flowchart TD
    Api --> Application
    Api --> Infrastructure
    Infrastructure --> Application
    Application --> Domain
```

An arrow means "has a project reference to".

| Layer          | Responsibility                 | Contains                               |
| -------------- | ------------------------------ | -------------------------------------- |
| Domain         | Business rules                 | Entities, enums, `DomainException`     |
| Application    | Steps of each use case         | Services, interfaces, DTOs, validation |
| Infrastructure | Database and external services | EF Core, Identity, payment, email      |
| Api            | HTTP                           | Controllers, middleware, `Program.cs`  |

**Dependency rule:** references point toward `Domain`. `Domain` references no other layer and no external package.

## Folder structure

```
event-ticketing-platform/
├── docs/
└── src/
    ├── Ticketing.Domain/
    │   ├── Entities/
    │   ├── Enums/
    │   └── Exceptions/
    ├── Ticketing.Application/
    │   ├── Common/
    │   │   └── Exceptions/
    ├── Ticketing.Infrastructure/
    │   ├── Identity/             user account
    │   ├── Persistence/          AppDbContext
    │   │   ├── Configurations/   one class per table
    │   │   └── Migrations/
    │   └── DependencyInjection.cs
    └── Ticketing.Api/
        ├── Common/
        ├── Controllers/
        └── Program.cs
```

`Application` will be organized by feature (`Events/`, `Orders/`), not by file type.

## Where does a new file go?

| The file contains                 | Layer          |
| --------------------------------- | -------------- |
| A business rule                   | Domain         |
| The steps of a use case           | Application    |
| Database or external service code | Infrastructure |
| HTTP code                         | Api            |

## Design decisions

**Entities protect their own rules.**
Properties have private setters. State changes go through methods such as `Event.Publish()`, so an entity cannot skip its rules.

**EF Core is used without repositories.**
Services query through the `IAppDbContext` interface. `DbContext` already works as a unit of work. The cost is that `Application` depends on the base EF Core package, but not on PostgreSQL.

**`ApplicationUser` is in Infrastructure.**
It inherits from an ASP.NET Core Identity class. Domain entities store only the user's `Guid`.

**Stock reservation and ticket scanning use atomic SQL updates.**
Loading an entity, changing it and saving it is not safe when two requests run together. These two operations check and change the row in one `UPDATE`.

**Table details are in configuration classes.**
Each table has one class in `Persistence/Configurations/`, so entities stay free of database attributes.

**Secrets are never committed.**
In development, the connection string is stored in .NET User Secrets.

## Related documents

- [Database design](database-design.md)
