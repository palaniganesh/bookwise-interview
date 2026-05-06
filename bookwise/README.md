# BookWise — Interview Coding Exercise

Welcome! This repository contains a starter codebase for the **BookWise** online library platform.

Your goal during this session is to implement one or more of the stories described below.

---

## Project Structure

```
BookWise.sln
├── BookWise.Api            → ASP.NET Core 8 Web API (controllers, middleware, DI wiring)
├── BookWise.Application    → Business logic (MediatR handlers, interfaces, DTOs)
├── BookWise.Domain         → Entities, enums, repository interfaces
├── BookWise.Infrastructure → EF Core, Redis, Service Bus, repositories
└── BookWise.Tests          → xUnit tests (Moq + FluentAssertions)
```

---

## Stories — Pick One to Implement

### Story 1 — Book Search with Caching
File: `BookWise.Application/Books/Queries/SearchBooksQuery.cs`

Search for books by title, author, or genre.
- Results should come from **Redis cache** when available.
- Cache must be invalidated when a book's status changes.
- Cover image URLs come from **Azure Blob Storage**.

### Story 2 — Borrow a Book ⭐ (Recommended)
File: `BookWise.Application/Borrowings/Commands/BorrowBookCommand.cs`

Allow a member to borrow an available book.
- Enforce per-tier borrow limits and loan durations.
- The request must be **idempotent**.
- Publish a `BookBorrowedEvent` to **Azure Service Bus** after a successful borrow.

### Story 3 — Overdue Book Detection (Kafka Consumer)
File: `BookWise.Infrastructure/Messaging/OverdueCheckConsumer.cs`

A **MassTransit Kafka Rider** consumer that detects overdue borrowings.
- Runs when a `DailyOverdueCheckMessage` arrives on the Kafka topic.
- Publishes `OverdueReminderEvent` to Service Bus for each overdue borrowing.
- Must be **idempotent** — `IsOverdueNotified` prevents duplicate reminders.

### Story 4 — Return a Book
File: `BookWise.Application/Borrowings/Commands/ReturnBookCommand.cs`

Allow a member to return a borrowed book.
- Validate the member owns the active borrowing.
- Update book status back to Available.
- Publish a `BookReturnedEvent` and invalidate the cache.

---

## How to Run Locally

> **Prerequisites:** .NET 8 SDK, SQL Server (or Docker), Redis (or Docker)

```bash
# Restore packages
dotnet restore

# Apply database migrations (after adding your first EF migration)
dotnet ef database update --project BookWise.Infrastructure --startup-project BookWise.Api

# Run the API
dotnet run --project BookWise.Api

# Run tests
dotnet test
```

Update connection strings in `BookWise.Api/appsettings.Development.json` before running.

---

## Notes for the Candidate

- Look for `// TODO` comments — they guide you through the implementation steps.
- Focus on correctness and clarity first; talk through any trade-offs as you go.
- You don't need to wire up a real Redis or Service Bus — feel free to mock or stub those dependencies.
- Tests are in `BookWise.Tests` — implement the skipped test cases as you go or after finishing the handler.
