# Phase 4: Infrastructure

## Layer
`Infrastructure/Repositories/` and `Infrastructure/Data/`. Imports Domain + Application. No API imports.

## Files

| File Path | Layer | New / Modify |
|---|---|---|
| `Infrastructure/Repositories/UserGardenRepository.cs` | Infrastructure | New |
| `Infrastructure/Repositories/InventoryRepository.cs` | Infrastructure | New |
| `Infrastructure/Repositories/UnitOfWork.cs` | Infrastructure | Modify |

## Steps

1. Create `UserGardenRepository` extending `GenericRepository<UserGarden>` and implementing `IUserGardenRepository`. Implement `GetByUserIdWithDetailsAsync(Guid userId)`: query `_dbSet` with `.Include(g => g.Plots.Where(p => !p.IsDeleted)).ThenInclude(p => p.PlantedFlower).ThenInclude(pf => pf.FlowerTemplate)` filtered by `g.UserId == userId && !g.IsDeleted`. **Add a filter on the ThenInclude for PlantedFlower**: `.ThenInclude(p => p.PlantedFlower == null || p.PlantedFlower.IsDeleted ? null : p.PlantedFlower)` — or apply a global query filter in `OnModelCreating` for `PlantedFlower` where `!IsDeleted`. Without this, soft-deleted flowers appear as still planted. Use `AsNoTracking` for GET; tracking for mutation paths.

2. Implement `GetPlotByIdWithFlowerAsync(Guid plotId)` in `UserGardenRepository`: query `_context.Plots` (the existing `DbSet<Plot>` on `AppDbContext`) with `.Include(p => p.Garden).Include(p => p.PlantedFlower).ThenInclude(pf => pf!.FlowerTemplate)` where `p.Id == plotId && !p.IsDeleted`. This method requires tracking because the caller will mutate the plot and its flower.

3. Create `InventoryRepository` extending `GenericRepository<UserInventory>` and implementing `IInventoryRepository`. Implement `GetByUserIdWithDetailsAsync(Guid userId)`: query `_dbSet` with `.Include(ui => ui.InventoryItems).ThenInclude(ii => ii.Item).Include(ui => ui.InventoryItems).ThenInclude(ii => ii.FlowerTemplate)` where `ui.UserId == userId && !ui.IsDeleted`. Use `AsNoTracking` since this is a read-only path; the care/plant mutations go through a separate tracked lookup on `InventoryItems`.

4. Add two tracked lookup methods to `InventoryRepository`:
   - `GetInventoryItemForCareAsync(Guid inventoryId, ItemType itemType)` — tracked `InventoryItem` where `ii.InventoryId == inventoryId && ii.Item.Type == itemType && ii.Quantity > 0 && !ii.IsDeleted`, with `.Include(ii => ii.Item)`
   - `GetSeedInventoryItemAsync(Guid inventoryId, Guid flowerTemplateId)` — tracked `InventoryItem` where `ii.InventoryId == inventoryId && ii.FlowerTemplateId == flowerTemplateId && ii.Quantity > 0 && !ii.IsDeleted`, with `.Include(ii => ii.FlowerTemplate)`
   Both must NOT use `AsNoTracking` — these are mutated by the service in the same UoW transaction.

5. Update `UnitOfWork`: add `IUserGardenRepository UserGardens` and `IInventoryRepository Inventories` constructor parameters and properties, following the identical pattern used by the existing five repositories. Update the constructor signature and property initializations. No other changes to commit/rollback logic are needed.

## Success Criteria
- `dotnet build` on the `Infrastructure` project produces zero errors.
- Integration test `UserGardenRepository_GetByUserIdWithDetailsAsync_ReturnsNullForUnknownUser` passes against a test database (or in-memory EF Core provider): create a fresh `AppDbContext` with no data, call `GetByUserIdWithDetailsAsync(Guid.NewGuid())`, assert result is null.
- Integration test `UserGardenRepository_GetPlotByIdWithFlowerAsync_LoadsFlower` passes: seed one `UserGarden` with one `Plot` containing a `PlantedFlower`, call the method, assert `plot.PlantedFlower != null` and `plot.Garden != null`.
- `UnitOfWork` constructor compiles with the two new parameters without any existing test breaking.

## Risks
- `GetPlotByIdWithFlowerAsync` queries `_context.Plots` directly rather than going through `_dbSet` (which is `UserGarden`). This is intentional and correct, but the method must be on `UserGardenRepository` not `GenericRepository` because it accesses a sibling `DbSet` — document why to avoid reviewer confusion.
- Two `Include` chains for `InventoryItems` in `InventoryRepository` produce two LEFT JOINs, which is acceptable for the inventory size expected in this game. If item counts grow, revisit with a split-query approach.
- `UnitOfWork` constructor already has six parameters; adding two more makes eight total. This is within acceptable limits but note it for future refactoring to a factory/locator pattern.
