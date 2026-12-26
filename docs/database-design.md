# Database Design

Database: PostgreSQL, accessed through EF Core.

## Overview

An organizer creates an **event** with **ticket types**. A buyer makes an **order** with **items**. A **payment** confirms the order, then **tickets** are created and scanned at the gate.

```mermaid
erDiagram
    USER ||--o{ EVENT : organizes
    USER |o--o{ ORDER : places
    USER ||--o{ EVENT_STAFF : "works as"
    USER |o--o{ TICKET : scans
    EVENT ||--o{ TICKET_TYPE : has
    EVENT ||--o{ EVENT_STAFF : has
    EVENT ||--o{ ORDER : receives
    EVENT ||--o{ TICKET : admits
    ORDER ||--|{ ORDER_ITEM : contains
    ORDER ||--o{ PAYMENT : "paid by"
    TICKET_TYPE ||--o{ ORDER_ITEM : "sold as"
    ORDER_ITEM ||--o{ TICKET : generates
```

`USER` is the ASP.NET Core Identity table (`AspNetUsers`).

## Tables

### Event

| Column      | Type         | Null | Notes                       |
| ----------- | ------------ | ---- | --------------------------- |
| Id          | uuid         | No   | Primary key                 |
| OrganizerId | uuid         | No   | FK to User                  |
| Title       | varchar(200) | No   |                             |
| Description | text         | No   |                             |
| VenueName   | varchar(200) | No   |                             |
| Address     | varchar(500) | No   |                             |
| StartsAt    | timestamptz  | No   |                             |
| EndsAt      | timestamptz  | No   | Must be after StartsAt      |
| Status      | varchar(20)  | No   | Draft, Published, Cancelled |
| CreatedAt   | timestamptz  | No   |                             |

### TicketType

| Column      | Type          | Null | Notes                        |
| ----------- | ------------- | ---- | ---------------------------- |
| Id          | uuid          | No   | Primary key                  |
| EventId     | uuid          | No   | FK to Event                  |
| Name        | varchar(100)  | No   | Example: Regular, VIP        |
| Price       | numeric(10,2) | No   | Current price                |
| Capacity    | integer       | No   | Total number of tickets      |
| Available   | integer       | No   | Tickets not sold or reserved |
| MaxPerOrder | integer       | No   |                              |

### Order

| Column           | Type          | Null | Notes                                |
| ---------------- | ------------- | ---- | ------------------------------------ |
| Id               | uuid          | No   | Primary key                          |
| OrderNumber      | varchar(30)   | No   | Unique, shown to the buyer           |
| EventId          | uuid          | No   | FK to Event                          |
| UserId           | uuid          | Yes  | FK to User, null for guest checkout  |
| BuyerName        | varchar(150)  | No   |                                      |
| BuyerEmail       | varchar(256)  | No   | Tickets are sent here                |
| BuyerPhone       | varchar(20)   | No   |                                      |
| TotalAmount      | numeric(10,2) | No   |                                      |
| Status           | varchar(20)   | No   | Pending, Paid, Expired, Refunded     |
| ReservedUntil    | timestamptz   | No   | End of the stock reservation         |
| CreatedAt        | timestamptz   | No   |                                      |
| PaidAt           | timestamptz   | Yes  |                                      |
| TicketsEmailedAt | timestamptz   | Yes  | Null means the email is not sent yet |

### OrderItem

| Column       | Type          | Null | Notes                  |
| ------------ | ------------- | ---- | ---------------------- |
| Id           | uuid          | No   | Primary key            |
| OrderId      | uuid          | No   | FK to Order            |
| TicketTypeId | uuid          | No   | FK to TicketType       |
| Quantity     | integer       | No   |                        |
| UnitPrice    | numeric(10,2) | No   | Price at purchase time |

### Payment

| Column                | Type          | Null | Notes                                |
| --------------------- | ------------- | ---- | ------------------------------------ |
| Id                    | uuid          | No   | Primary key                          |
| OrderId               | uuid          | No   | FK to Order                          |
| Amount                | numeric(10,2) | No   |                                      |
| Status                | varchar(20)   | No   | Pending, Succeeded, Failed, Refunded |
| ProviderTransactionId | varchar(100)  | Yes  | Paymob transaction ID, unique        |
| CreatedAt             | timestamptz   | No   |                                      |

### Ticket

One row is one person and one QR code.

| Column          | Type        | Null | Notes                                   |
| --------------- | ----------- | ---- | --------------------------------------- |
| Id              | uuid        | No   | Primary key                             |
| OrderItemId     | uuid        | No   | FK to OrderItem                         |
| EventId         | uuid        | No   | FK to Event, repeated for fast scanning |
| Status          | varchar(20) | No   | Valid, Used, Cancelled                  |
| UsedAt          | timestamptz | Yes  |                                         |
| ScannedByUserId | uuid        | Yes  | FK to User                              |

### EventStaff

Primary key: `(EventId, UserId)`

| Column     | Type        | Null | Notes       |
| ---------- | ----------- | ---- | ----------- |
| EventId    | uuid        | No   | FK to Event |
| UserId     | uuid        | No   | FK to User  |
| AssignedAt | timestamptz | No   |             |

### RefreshTokens

| Column    | Type        | Null | Notes                          |
| --------- | ----------- | ---- | ------------------------------ |
| Id        | uuid        | No   | Primary key                    |
| UserId    | uuid        | No   | FK to User, cascade delete     |
| TokenHash | varchar(64) | No   | SHA-256 of the token, unique   |
| ExpiresAt | timestamptz | No   |                                |
| CreatedAt | timestamptz | No   |                                |
| RevokedAt | timestamptz | Yes  | Null means the token is active |

## Statuses

```
Event:    Draft → Published → Cancelled

Order:    Pending → Paid → Refunded
             └────→ Expired → Paid   (late payment, stock still available)

Payment:  Pending → Succeeded → Refunded
             └────→ Failed

Ticket:   Valid → Used
             └──→ Cancelled
```

There is no "Finished" event status. `EndsAt` already gives this information.

If a late payment arrives and the stock is gone, the order stays `Expired` and the payment is refunded.

## Constraints

| Table      | Rule                                             | Purpose                                   |
| ---------- | ------------------------------------------------ | ----------------------------------------- |
| Event      | CHECK `EndsAt > StartsAt`                        | Valid dates                               |
| TicketType | CHECK `Available >= 0 AND Available <= Capacity` | Final protection against overselling      |
| TicketType | CHECK `Price >= 0`                               | No negative prices                        |
| TicketType | CHECK `MaxPerOrder > 0`                          | At least one ticket per order             |
| Order      | UNIQUE `OrderNumber`                             | No duplicate order numbers                |
| OrderItem  | CHECK `Quantity > 0`                             | No empty items                            |
| OrderItem  | UNIQUE `(OrderId, TicketTypeId)`                 | One row per ticket type in an order       |
| Payment    | UNIQUE `ProviderTransactionId`                   | The same webhook cannot be recorded twice |

## Indexes

| Table | Columns                   | Used by                           |
| ----- | ------------------------- | --------------------------------- |
| Event | `(Status, StartsAt)`      | Browsing published events by date |
| Order | `(Status, ReservedUntil)` | The job that finds expired orders |

Unique constraints create their own indexes. EF Core also adds indexes on foreign keys.

## Design decisions

**`Available` is stored, not calculated.**
One atomic `UPDATE` can check and reduce the stock, so two buyers cannot take the last ticket. A calculated value needs a read first and a write after it, and another request can run between them.

**`Ticket` references `OrderItem`, not only `Order`.**
One order can contain Regular and VIP tickets. `OrderItem` tells us the type and the price paid for each ticket.

**`Ticket.EventId` is repeated.**
It can be found through `OrderItem`, but storing it lets the gate scan check the event and the status in one `UPDATE` without joins.

**`OrderItem.UnitPrice` is a copy.**
Changing a ticket price later must not change old orders.

**One order is for one event.**
This keeps checkout, refunds and sales reports simple.

**`Payment` is separate from `Order`.**
A buyer can fail and try again, so one order can have many payment attempts.

## General rules

- **Money:** `decimal` in C#, `numeric(10,2)` in PostgreSQL. Never `double`.
- **Currency:** EGP.
- **Dates:** stored in UTC.
- **Enums:** stored as text.
- **IDs:** created with `Guid.CreateVersion7()`, which is ordered by time.
- **Deleting:** foreign keys use `Restrict`. Events and orders are cancelled or refunded, never deleted.
