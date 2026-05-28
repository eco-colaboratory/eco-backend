# Phase 1: Domain Additions

## Layer
`Domain/` — Entities, Enums, Repository interfaces. Zero imports from Application or Infrastructure.

## Files

| File Path | Layer | New / Modify |
|---|---|---|
| `Domain/Entities/PlantedFlower.cs` | Domain | Modify |
| `Domain/Enums/CareAction.cs` | Domain | New |
| `Domain/Repositories/IUserGardenRepository.cs` | Domain | New |
| `Domain/Repositories/IInventoryRepository.cs` | Domain | New |
| `Domain/Repositories/IUnitOfWork.cs` | Domain | Modify |

## Steps

1. Add a nullable `DateTime? LastPesticideAt` property to `PlantedFlower`, placed immediately after `LastFertilizedAt` and before `PlantedAt` to keep temporal properties grouped. No other logic changes.

2. Create a `CareAction` enum in `Domain/Enums/CareAction.cs` with three members: `Water`, `Fertilize`, `Pesticide`. The values must map logically to `ItemType.WATER`, `FERTILIZER`, `PESTICIDE` so services can convert between them without a lookup table.

3. Create `IUserGardenRepository` extending `IGenericRepository<UserGarden>`. Declare two methods beyond the generic base: one that retrieves a full garden by user ID with all plots and planted flowers eagerly loaded (returns `UserGarden?`), and one that retrieves a single plot by its ID with its planted flower eagerly loaded (returns `Plot?`).

4. Create `IInventoryRepository` extending `IGenericRepository<UserInventory>`. Declare two methods:
   - `GetByUserIdWithDetailsAsync(Guid userId)` — retrieves inventory with items, Item and FlowerTemplate eager loaded (returns `UserInventory?`)
   - `GetSeedInventoryItemAsync(Guid inventoryId, Guid flowerTemplateId)` — returns a **tracked** `InventoryItem` (with FlowerTemplateId == flowerTemplateId) for mutation (quantity decrement on plant). Must NOT use `AsNoTracking`.
   - `GetInventoryItemForCareAsync(Guid inventoryId, ItemType itemType)` — returns a **tracked** `InventoryItem` (with Item.Type == itemType, Quantity > 0) for care action consumption.

5. Add `IUserGardenRepository UserGardens` and `IInventoryRepository Inventories` as read-only properties to `IUnitOfWork`, following the same pattern as the existing `IItemRepository Items` property declaration.

## Success Criteria
- `dotnet build` on the `Domain` project produces zero errors and zero warnings after all changes.
- `IUnitOfWork` has exactly two new properties visible in the interface: `UserGardens` and `Inventories`.
- `PlantedFlower` has five date/time properties: `PlantedAt`, `LastWateredAt`, `LastFertilizedAt`, `LastPesticideAt`, and no others.
- `CareAction` enum file compiles and has exactly three members.

6. Add unique constraint declarations to `IUserGardenRepository` doc comment:
   - `UserGarden.UserId` must have a unique DB index (enforced in Phase 6 migration via `modelBuilder.Entity<UserGarden>().HasIndex(g => g.UserId).IsUnique()`)
   - `(InventoryItem.InventoryId, InventoryItem.ItemId)` composite unique index (only when ItemId is not null — partial index)
   Both constraints prevent duplicate-creation race conditions and duplicate care-item rows.

## Risks
- Adding `LastPesticideAt` to the entity without a corresponding migration will cause EF Core to throw at startup until Phase 6 is applied — mitigation: run all phases in order; do not deploy to a live DB between Phase 1 and Phase 6.
- `IUserGardenRepository` method signatures that rely on EF Core Include syntax will only be verified at the Infrastructure layer; keep signatures return-type-only at this phase.
