# Phase 3: Application Services

## Layer
`Application/Services/` and `Application/Mapper/`. Imports Domain + Application interfaces/DTOs only.

## Files

| File Path | Layer | New / Modify |
|---|---|---|
| `Application/Services/GardenService.cs` | Application | New |
| `Application/Services/InventoryService.cs` | Application | New |
| `Application/Services/UserService.cs` | Application | Modify |
| `Application/Mapper/MappingProfile.cs` | Application | Modify |

## Steps

1. Create `GardenService` implementing `IGardenService`. Inject `IUnitOfWork` and `IMapper`. Implement `GetOrCreateGardenAsync`: parse and validate `userId` as a Guid; query `_unitOfWork.UserGardens.GetByUserIdWithDetailsAsync`; if null, open a transaction, create a `UserGarden` with `GardenName = "My Garden"` and 12 `Plot` entities (PlotIndex 0–11), save via `CommitAsync`. **Wrap the insert in a try/catch for `DbUpdateException`** — if a unique constraint violation occurs (concurrent first call), catch and re-query to return the already-created garden instead of propagating a 500. Re-query after creation to get the fully loaded state. Map to `GardenStateDto` and return success.

2. Implement `PlantFlowerAsync` in `GardenService`. Parse `plotId` and `flowerTemplateId` as Guids (return `ApiError` 400 on parse failure). Load the plot with `GetPlotByIdWithFlowerAsync` (must Include Garden navigation). Add explicit null guard: `if (plot?.Garden == null) return 404`. Check ownership (`plot.Garden.UserId == userId`) — return 403 on mismatch. Verify `plot.PlantedFlowerId == null` — return 400 `PlotOccupied` otherwise. Call `_unitOfWork.Inventories.GetSeedInventoryItemAsync(inventoryId, flowerTemplateId)` for a **tracked** seed item — return 400 `FlowerTemplateNotInInventory` if null or quantity == 0. Inside a transaction: decrement quantity (delete row if reaches 0), create `PlantedFlower` with `CurrentXp = 0`, `PlantedAt = DateTime.UtcNow`, **`UserId = userId`** (must be set explicitly), set `plot.PlantedFlowerId`, commit. Return updated `PlotDto`.

3. Implement `CareForFlowerAsync` in `GardenService`. Load and ownership-check the plot as in step 2. Verify `plot.PlantedFlower != null` — return 400 `PlotEmpty` if null. Map `CareAction` to `ItemType`. Find the matching inventory item where `InventoryItem.Item.Type == itemType` and quantity > 0 — return 400 `InsufficientItem` if absent. Determine the cooldown timestamp on `PlantedFlower` for the given action. Compute elapsed seconds since that timestamp; if less than `item.CooldownTime`, return 400 `CareOnCooldown`. Inside a transaction: decrement inventory quantity (delete if zero), add `item.ReceivedExp` to `plantedFlower.CurrentXp`, update the correct `LastXxxAt` timestamp to `DateTime.UtcNow`, commit. Map and return `CareResponseDto`.

4. Implement `HarvestFlowerAsync` in `GardenService`. Load and ownership-check the plot (null-guard `plot.Garden`). Verify flower exists. Inside a transaction: capture the flower template. Soft-delete `PlantedFlower` (`IsDeleted = true`, `DeletedAt = DateTime.UtcNow`). Set `plot.PlantedFlowerId = null`. **Use `ExecuteUpdateAsync` for atomic currency increment** — never read-modify-write `User.Currency`:
   ```csharp
   await _context.Users
       .Where(u => u.Id == userId)
       .ExecuteUpdateAsync(s => s.SetProperty(u => u.Currency, u => u.Currency + flowerTemplate.BasePrice));
   ```
   Commit. Then do a single `SELECT user.Currency` to get the new total for the response. Build `HarvestRewardDto`. Return success.

5. Create `InventoryService` implementing `IInventoryService`. Parse `userId`, query `_unitOfWork.Inventories.GetByUserIdWithDetailsAsync`. If null: **lazy-create** an empty `UserInventory` for the user (mirrors `GetOrCreateGardenAsync` pattern) so pre-existing users registered before this change are handled gracefully — do not return 404. Map each `InventoryItem` to `InventoryItemDto`. Return `InventoryDto`.

6. Extend `UserService.Register`: the existing code already creates `UserInventory` via `AttachUserInventory(newUser)`. After the commit succeeds, add starter `InventoryItem` rows using an **upsert pattern** (increment quantity if row with same (InventoryId, ItemId) exists, else insert) to be safe against duplicate calls. Items: 5x Water, 3x Fertilizer, 2x Pesticide, 2x Sunflower seed, 2x Rose seed. Look up catalog IDs by name. If any catalog item not found, skip and `push_warning` equivalent — do not fail registration.

7. Add AutoMapper mappings in `MappingProfile`:
   - `UserGarden → GardenStateDto` (with `ForMember` for `Plots` mapped from `garden.Plots`).
   - `Plot → PlotDto`.
   - `PlantedFlower → PlantedFlowerDto`.
   - `UserInventory → InventoryDto` (with `Items` mapped from `inventory.InventoryItems`).
   - `InventoryItem → InventoryItemDto` (with `ItemName` from `src.Item.Name` and `FlowerTemplateName` from `src.FlowerTemplate.Name`, both using null-conditional).

## Success Criteria
- `dotnet build` on the `Application` project produces zero errors.
- Unit test `GardenService_GetOrCreateGarden_CreatesGardenWith12Plots` passes: stub `IUnitOfWork` returning null from `GetByUserIdWithDetailsAsync` on first call; verify `AddAsync` is called once for the garden and `CommitAsync` is called.
- Unit test `GardenService_CareForFlower_ReturnsOnCooldownError_WhenCooldownNotElapsed` passes: arrange a `PlantedFlower.LastWateredAt = DateTime.UtcNow`, call `CareForFlowerAsync` with `CareAction.Water`; assert `Error.Code == 400` and message contains `CareOnCooldown`.
- Unit test `GardenService_PlantFlower_Returns403_WhenOwnershipMismatch` passes: arrange plot owned by a different `UserId`; assert `Error.Code == 403`.
- Unit test `UserService_Register_SeedsStarterInventory` passes: verify `AddAsync` is called for `UserInventory` and for five `InventoryItem` rows after successful registration.

## Risks
- `UserService.Register` currently has a single transaction block. Adding inventory creation to the same transaction increases the transaction scope; if the inventory seed items are not found in the DB the registration should still succeed (degraded starter pack is preferable to registration failure) — mitigation: null-guard every seed lookup and skip missing items.
- AutoMapper `ForMember` for nested nullable navigation properties (`PlantedFlower?`) must use `NullSubstitute` or a conditional lambda to avoid `NullReferenceException` when the plot is empty — mitigation: explicitly configure the mapping with `opt.MapFrom(src => src.PlantedFlower != null ? _mapper.Map<PlantedFlowerDto>(src.PlantedFlower) : null)`.
