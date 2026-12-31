# Zero-Trust Enterprise Integration Gateway — Interview & Revision Notes

> Living Q&A study guide built from daily Grill Mode sessions. Review before senior .NET / Azure Integration interviews.

---

## Day 1 — ASP.NET Core Web API, DTOs, DI Lifetimes & Thread-Safe Storage

### Q1: Why separate `IngestEventRequest` (DTO) from `IntegrationEvent` (Domain Model)?
**Scenario:** *A teammate proposes deleting `IngestEventRequest.cs` and accepting `IntegrationEvent` directly in `EventsController.Ingest([FromBody] IntegrationEvent evt)` to reduce boilerplate. Why reject that PR?*

**Best Answer:**
1. **Boundary Validation (`[Required]`, `[StringLength]`):** `IngestEventRequest` acts as the border guard at the HTTP edge. Without it, blank or oversized (e.g., 50 MB) payloads pass through and crash downstream SQL column limits or Service Bus message size limits with `500` errors instead of failing fast with `400 Bad Request`.
2. **Prevents Over-Posting / Mass Assignment (Security):** `IntegrationEvent` contains gateway-owned fields (`Id`, `ReceivedAtUtc`, `Status`). Accepting it directly lets a malicious or buggy caller sneak `"status": 1` (`Processed`), fake timestamps, or overwrite your internal primary key. Because `IngestEventRequest` only exposes the 4 caller-owned fields, ASP.NET Core ignores any extra fields sent in JSON.
3. **Decouples Public HTTP Contract from Internal Schema:** When internal database fields are renamed or added on `IntegrationEvent` (e.g., `RawPayloadJson` or `RetryCount`), the C# compiler flags the mapping inside `EventsController` so you fix it in one place — without changing `IngestEventRequest` or breaking external upstream callers (ERP, CRM, WMS).

---

### Q2: DI Lifetimes (`AddSingleton` vs. `AddScoped`) & `ConcurrentDictionary`
**Scenario:**
1. *In `Program.cs`, someone changes `AddSingleton<IEventStore, InMemoryEventStore>()` to `AddScoped<IEventStore, InMemoryEventStore>()`. What exact bug happens when sending Request #1 (`POST ORD-2026-001`) followed by Request #2 (duplicate `POST ORD-2026-001`)?*
2. *With `AddSingleton`, why does `InMemoryEventStore` need `ConcurrentDictionary` instead of a plain `Dictionary`?*

**Best Answer:**
1. **Why `AddScoped` breaks Day 1:** `AddScoped` creates a **brand-new `InMemoryEventStore` instance per HTTP request** and throws it away when the request ends.
   - Request #1 saves `ORD-2026-001` into an in-memory dictionary that is immediately discarded.
   - Request #2 gets a fresh, empty dictionary → duplicate detection fails (returns `201 Created` again instead of `409 Conflict`).
   - Any `GET /api/events` call also gets a fresh empty dictionary and returns `[]`.
   - *(Note: On Day 2, `SqlEventStore` + EF Core `DbContext` **must** be `Scoped` because `DbContext` is per-request and not thread-safe, while the real data persists in SQL Server.)*
2. **Why `ConcurrentDictionary` instead of plain `Dictionary`:** Both store key-value pairs, **but a plain `Dictionary` is NOT thread-safe**. Because `InMemoryEventStore` is a **Singleton**, ASP.NET Core handles multiple HTTP requests hitting it on different threads at the exact same millisecond. Concurrent writes to a plain `Dictionary` corrupt its internal hash buckets and cause random exceptions or dropped events. `ConcurrentDictionary` handles concurrent reads/writes safely and makes `TryAdd` atomic.

---

### Q3: Async Interface Design (`Task<T>` + `CancellationToken`) & Atomic Idempotency (`TryAddAsync`)
**Scenario:**
1. *Why make `IEventStore` methods return `Task<...>` and accept `CancellationToken` on Day 1 when `InMemoryEventStore` runs instantaneously in RAM?*
2. *Why design one method `TryAddAsync` returning `Task<bool>` instead of two separate methods `ExistsAsync(eventId)` followed by `AddAsync(evt)`?*

**Best Answer:**
1. **Async + `CancellationToken` from Day 1:**
   - **Zero-rewrite persistence swap:** Keeping `IEventStore` async lets Day 2 swap `InMemoryEventStore` for `SqlEventStore` (EF Core + SQL Server) by changing 1 line in `Program.cs` — `EventsController` doesn't need to be rewritten from sync to async.
   - **Resource protection:** `CancellationToken` acts like JavaScript's `AbortSignal`. If an HTTP client disconnects or times out mid-request, ASP.NET Core signals the token so in-flight SQL queries abort cleanly instead of hanging and exhausting the DB connection pool.
2. **Single Atomic `TryAddAsync` vs. `ExistsAsync` + `AddAsync` (Race Condition):**
   - Splitting check and insert into two calls creates a **check-then-act race condition**:
     ```text
     t = 1ms  Request A: ExistsAsync("ORD-1") -> false
     t = 2ms  Request B: ExistsAsync("ORD-1") -> false  (A hasn't saved yet!)
     t = 3ms  Request A: AddAsync("ORD-1")    -> SAVED
     t = 4ms  Request B: AddAsync("ORD-1")    -> DUPLICATE SAVED / CRASH!
     ```
   - An **atomic** `TryAddAsync` performs the check and insert as **one indivisible step** so no other request can slip in between:
     - **Day 1:** `ConcurrentDictionary.TryAdd` locks that key's bucket internally so only one thread wins (`true` → `201 Created`; loser gets `false` → `409 Conflict`).
     - **Day 2:** SQL Server's **Unique Index on `EventId`** enforces the exact same atomicity across multiple API instances.

---

### Quick Day 1 Design Notes
- **Why `EventStatus` is an `enum` while `EventType` and `SourceSystem` are `string`s:** `EventStatus` is a closed, gateway-owned state machine (`Received`, `Processed`, `Failed`). `EventType` and `SourceSystem` are open, upstream-owned vocabularies — making them enums would force code changes and redeployments every time an upstream team adds a new event type.
- **Why `Guid.CreateVersion7()` for `Id`:** UUIDv7 is time-ordered, so SQL Server's clustered index appends sequentially instead of fragmenting like random v4 GUIDs.
- **Why `CreatedAtAction(nameof(GetByEventId), ...)`:** Returns REST-compliant `201 Created` + a `Location` header pointing to `GET /api/events/{eventId}`, and uses `nameof(...)` so refactoring the method name is caught at compile time.
