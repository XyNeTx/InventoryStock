# InventoryStock — Learning Plan

> Self-study project to build **SQL Server / EF Core performance skills** on a realistic
> inventory + warehouse + BOM domain (manufacturing / supply chain).
> Pace: ~1 hour per day.

## ⚠️ How to work with me (instructions for Claude Code)

- **I write all the code myself to practice.** Do NOT implement features or edit files unless I explicitly ask.
- Your role: explain concepts, give **hints**, ask guiding questions, and **review** what I wrote.
- When reviewing: list issues by priority (🔴 must fix / 🟡 should fix / ⚪ minor), explain *why*, and point to the exact file/line.
- Small illustrative snippets are fine; full implementations only when I ask.
- Plan first, ask only blocking questions, then act.
- Reply in **Thai**, keep technical terms in English.
- Always connect DB decisions to the **business question** they answer.

## Tech stack

- .NET 10, Minimal API, Scalar (OpenAPI UI)
- EF Core 10 + SQL Server 2022 (Docker, named volume `mssql-data`)
- Secrets: SA password in `.env` (git-ignored), connection string in `dotnet user-secrets` (key: `ConnectionStrings:Default`)
- EF Core SQL logging enabled in Development only
- Feature folders (no Clean Architecture) so the SQL stays visible

```
InventoryStock/
├─ docker-compose.yml
├─ plan.md
├─ src/InventoryStock.Api/
│   ├─ Data/ (InventoryDbContext.cs, Configurations/)
│   ├─ Entities/
│   ├─ Features/ (Stock/, Bom/, Reports/)   ← next
│   ├─ Migrations/
│   └─ Program.cs
└─ tools/InventoryStock.Seeder/              ← later
```

## Business questions the system must answer

1. How much of Part X is on hand right now, in which warehouse / location?
2. What moved in/out for Part X in the last 30 days, who did it, and why?
3. To build 100 units of product A, which parts and how many? (**BOM explosion**)
4. Which products use Part X? (**where-used**)
5. How much has a work order issued so far, and what is still missing?

## Schema (current state — migrated)

| Table | Key | Notes |
|---|---|---|
| `Part` | `PartId` Guid | `PartCode` unique, `PartType` enum (RawMaterial / SubAssembly / FinishedGood) |
| `Warehouse` | `WarehouseId` Guid | `WarehouseCode` unique, has `Locations` collection |
| `Location` | `LocationId` Guid | FK `WarehouseId`, unique `(WarehouseId, LocationCode)` |
| `StockMovement` | `MovementId` **bigint identity** | FK Part, Location, WorkOrder (nullable); signed `Qty`; `BalanceAfter`; check `Qty <> 0` |
| `BomLine` | `BOMLineId` Guid | FK `ParentPartId` + `ChildPartId` → Part; unique pair; checks: no self-reference, `QtyPer > 0` |
| `WorkOrder` | `WorkOrderId` Guid | `WorkOrderNo` unique, `Status` enum, check `Qty > 0` |

### Design decisions (and why)

- **Surrogate + business key:** Guid/bigint PK for joins, `*Code` / `*No` unique for humans and APIs. APIs accept codes, resolve to ids internally.
- **No `WarehouseId` on StockMovement:** derived via Location to avoid conflicting data (possible denormalization later if measured).
- **Signed `Qty`:** IN positive, OUT negative. **TRANSFER = 2 rows** (OUT at source + IN at destination).
- **Running balance in `BalanceAfter`** on each movement row (chosen to learn its trade-offs: concurrency, back-dated entries, "latest row" lookup).
- **BOM level is NOT stored:** computed with a recursive CTE; recursion stops when a child has no BOM lines.
- **`bigint` for StockMovement, Guid for master data** (StockMovement grows fastest; random Guid clustered keys fragment).
- **All FKs `Restrict`:** stock history is an audit trail; cancel (`WorkOrderStatus.Cancelled`) or deactivate instead of deleting.
- **Global conventions** (`ConfigureConventions`): `decimal(18,4)`, `string` max 100, enums stored as `nvarchar(20)` strings. Config files only override what differs.
- **Navigation rule:** add collection navigations only for small child sets (`Warehouse.Locations`, `Part.ParentBOMLines/ChildBOMLines`); never for unbounded ones (StockMovements, WorkOrders).
- Entities are plain `class` (not `record`); DTOs are `sealed record`; never expose entities from the API.

## Conventions

- SQL Server tables/columns: **PascalCase**, table names **singular** (`ToTable("Part")`)
- API: `/api/v1/kebab-case-plural`, JSON camelCase, enums as strings, errors as Problem Details (RFC 9457)
- DTOs: `{Verb}{Resource}Request`, `{Resource}Response`
- Commits: Conventional Commits (`feat:`, `chore:`, `fix:`)
- Line endings normalized via `.gitattributes`

## Progress

- [x] Day 1 — Docker SQL Server, API skeleton, EF Core wiring, secrets
- [x] Day 2 — Schema design (ERD, keys, decisions above)
- [x] Day 3 — Entities, Fluent API configurations, conventions, `InitialCreate` migration applied

## Roadmap

### Week 1 — Core features
- [ ] **Day 4 — Stock In API** (`POST /api/v1/stock-movements/receipts`): accept part/location codes, validate, compute `BalanceAfter`, insert in a transaction
- [ ] **Day 5 — Stock Out / Transfer / Adjust**: reject negative stock; transfer = 2 rows in one transaction
- [ ] **Day 6 — Balance & history APIs**: on-hand per part/location/warehouse; movement history with paging
- [ ] **Day 7 — BOM**: CRUD for BOM lines, explosion + where-used with recursive CTE (prevent cycles, `MAXRECURSION`)

### Week 2 — Seed data & baseline
- [ ] Seeder console app using `SqlBulkCopy` (e.g. 5k parts, 50k locations, 5–10M movements, multi-level BOMs)
- [ ] Learn: execution plans, `SET STATISTICS IO, TIME ON`, logical reads, statistics
- [ ] Write intentionally slow reports; record **baseline** numbers
- [ ] Resource: Brent Ozar free material (How to Think Like the Engine)

### Week 3 — Optimization (record before/after in README)
- [ ] Clustered vs non-clustered vs covering index; index for "latest balance per (PartId, LocationId)" (`IX_StockMovement_PartId` may become redundant)
- [ ] EF Core: `AsNoTracking`, projection, N+1, split queries, compiled queries
- [ ] Compare **running balance** vs separate `StockBalance` table
- [ ] Compare **bigint vs random Guid (`NEWID()`)** clustered key: insert time, size, fragmentation (`sys.dm_db_index_physical_stats`)
- [ ] Query Store, `sp_BlitzIndex`, parameter sniffing

### Week 4 — Concurrency & load
- [ ] k6 or NBomber load test on stock out
- [ ] Reproduce the running-balance race condition, fix with locking (`UPDLOCK`/`HOLDLOCK`) or row versioning
- [ ] RCSI, blocking/deadlock investigation
- [ ] Caching for read-heavy endpoints
- [ ] README: architecture, decisions, before/after table (portfolio + interview story)

### Optional later
- Oracle / PL-SQL basics, Angular basics

## Open questions / to decide

- `MovedAt`, `CreatedAt`: always UTC `DateTime` or switch to `DateTimeOffset`?
- `LocationType`: convert to enum (Storage / Receiving / QC)?
- Soft delete / `IsActive` for master data?
- Cleanup: unused `data/`, `log/`, `secrets/` folders at repo root (old bind-mount leftovers, git-ignored)
