# Plan: Garden Management API
Status: ðŸŸ¡ In Progress
Date: 2026-05-28
Mode: Hard

## Overview
REST endpoints that let the Godot client read and mutate garden state (plant, care, harvest) plus read inventory, built on the existing Clean Architecture stack. A starter-inventory seed is injected into the registration flow so every new player begins with playable items.

## Phases
- [x] Phase 1: Domain Additions â€” add `LastPesticideAt` to `PlantedFlower`, add `CareAction` enum, extend `IUnitOfWork` and add `IUserGardenRepository`
- [x] Phase 2: Application DTOs + Interfaces â€” all garden/inventory DTOs, `IGardenService`, `IInventoryService`, new `Constant` entries
- [x] Phase 3: Application Services â€” `GardenService` (get/init/plant/care/harvest), `InventoryService` (read), extend `UserService.Register` for starter pack, AutoMapper profiles
- [x] Phase 4: Infrastructure â€” `UserGardenRepository` with eager-load queries, update `UnitOfWork`, wire `AppDbContext` if needed
- [x] Phase 5: API Layer â€” `GardenController`, `InventoryController`, `PlantRequestValidator`, `CareRequestValidator`, `Program.cs` DI registrations
- [x] Phase 6: Migration â€” EF Core migration for `LastPesticideAt` column, verify schema

## Research Summary
The existing codebase uses a fully consistent set of conventions discovered during codebase review:
- Service methods return `(ApiResponse<T>? Success, ApiError? Error)` tuples â€” all new services match this exactly.
- `IUnitOfWork` owns all repository properties; new garden and inventory repositories must be added as properties there.
- `UnitOfWork` constructor injects all repos; the DI registration block in `Program.cs` must register every new type.
- `GenericRepository<T>` provides `AddAsync / Update / Delete / GetByIdAsync`; domain-specific queries (eager loads, ownership checks) go in a dedicated repository class.
- `AppDbContext` already defines `DbSet<UserGarden>`, `DbSet<Plot>`, `DbSet<PlantedFlower>`, `DbSet<InventoryItem>`, `DbSet<UserInventory>` â€” no new `DbSet` declarations needed; the OnModelCreating relationships are already wired.
- Constants live in `Application/Helpers/Constant.cs` under `Constant.Success` / `Constant.Error` / `Constant.Validation` â€” all new message strings go there.
- `ItemType` enum already has `WATER`, `FERTILIZER`, `PESTICIDE` â€” CareAction enum maps directly to these values.
- FluentValidation validators are registered as `IValidator<TRequest>` transients in `Program.cs`.

## Dependencies
- PostgreSQL database accessible (existing `DB_CONNECTION_STRING` env var)
- EF Core tooling available for migration (`dotnet ef migrations add`)
- Seeded `Item` rows with `ItemType.WATER`, `FERTILIZER`, `PESTICIDE` and seeded `FlowerTemplate` rows (already present in `Seeder.cs`)
- JWT auth configured (existing â€” no changes needed)

## Risks
- HIGH: `PlantedFlower` lacks `LastPesticideAt`; migration must run before any care endpoint can function â€” mitigation: Phase 6 migration is gated last; Phase 5 smoke tests use `dotnet build` first.
- HIGH: `UserGarden` unique constraint on `UserId` added to migration; `GetOrCreateGardenAsync` wraps insert in `try/catch DbUpdateException` to handle concurrent first calls.
- HIGH: `User.Currency` increment uses `ExecuteUpdateAsync` (atomic SQL) â€” never read-modify-write.
- HIGH: Soft-deleted `PlantedFlower` filtered via global query filter â€” no deleted flowers appear as planted.
- MEDIUM: Care action reads `Item.ReceivedExp` and `CooldownTime` from DB â€” seed data must match Godot constants (water=3600s/+20XP, fertilizer=7200s/+50XP, pesticide=7200s/+50XP).
- NOTED: `CommitAsync` disposes transaction in `finally` â€” on exception, service must return error immediately without reusing the same `UnitOfWork` instance.
- LOW: `InventoryItem` has three nullable FK columns (`ItemId`, `FlowerTemplateId`, `DecorId`); the starter-pack seeding must look up Items by `ItemType` and FlowerTemplates by name â€” mitigation: use `FirstOrDefaultAsync` with null guard and log a `push_warning`-equivalent if the seed item is missing.

## Session Notes

**Last active:** 2026-05-29 02:30
**Phase in progress:** (complete)
**Status:** ALL 6 phases complete - migration applied, API running at http://localhost:5226

### Decisions made this session
- Migration generated via dotnet ef migrations add AddGardenManagement
- Applied via dotnet ef database update (env vars loaded from .env)
- AppDbContext.OnModelCreating updated: unique index on UserGarden.UserId, partial unique index on (InventoryId,ItemId) where ItemId IS NOT NULL, global query filter on PlantedFlower.IsDeleted
- API startup confirmed: 'Database migrated and seeded successfully.'

### Next immediate action
Code review (Hard mode mandatory)
