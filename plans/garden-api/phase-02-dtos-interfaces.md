# Phase 2: Application DTOs + Interfaces

## Layer

`Application/` — DTOs, service interfaces, new Constant entries. Imports Domain only.

## Files

| File Path                                         | Layer       | New / Modify |
| ------------------------------------------------- | ----------- | ------------ |
| `Application/DTOs/Garden/GardenStateDto.cs`       | Application | New          |
| `Application/DTOs/Garden/PlotDto.cs`              | Application | New          |
| `Application/DTOs/Garden/PlantedFlowerDto.cs`     | Application | New          |
| `Application/DTOs/Garden/PlantRequest.cs`         | Application | New          |
| `Application/DTOs/Garden/CareRequest.cs`          | Application | New          |
| `Application/DTOs/Garden/CareResponseDto.cs`      | Application | New          |
| `Application/DTOs/Garden/HarvestRewardDto.cs`     | Application | New          |
| `Application/DTOs/Garden/HarvestRewardItemDto.cs` | Application | New          |
| `Application/DTOs/Inventory/InventoryDto.cs`      | Application | New          |
| `Application/DTOs/Inventory/InventoryItemDto.cs`  | Application | New          |
| `Application/Interfaces/IGardenService.cs`        | Application | New          |
| `Application/Interfaces/IInventoryService.cs`     | Application | New          |
| `Application/Helpers/Constant.cs`                 | Application | Modify       |

## Steps

1. Create all seven Garden DTOs under `Application/DTOs/Garden/`. Shape them exactly as specified in the design:
   - `GardenStateDto`: `GardenId (Guid)`, `GardenName (string)`, `Plots (List<PlotDto>)`.
   - `PlotDto`: `PlotId (Guid)`, `PlotIndex (int)`, `PlantedFlower (PlantedFlowerDto?)`.
   - `PlantedFlowerDto`: `Id (Guid)`, `FlowerTemplateId (Guid)`, `CurrentXp (int)`, `LastWateredAt (DateTime?)`, `LastFertilizedAt (DateTime?)`, `LastPesticideAt (DateTime?)`, `PlantedAt (DateTime)`.
   - `PlantRequest`: `FlowerTemplateId (string)` — kept as string to allow validation before Guid parse.
   - `CareRequest`: `Action (CareAction)` — the enum from `Domain/Enums/CareAction`.
   - `CareResponseDto`: `UpdatedPlot (PlotDto)`, `ConsumedItemId (Guid)`, `RemainingQuantity (int)`.
   - `HarvestRewardDto`: `PlotId (Guid)`, `HarvestedFlowerId (Guid)`, `RewardItems (List<HarvestRewardItemDto>)`, `NewCurrencyTotal (int)`.
   - `HarvestRewardItemDto`: `ItemName (string)`, `Quantity (int)`.

2. Create `InventoryDto` and `InventoryItemDto` under `Application/DTOs/Inventory/`. `InventoryItemDto` must include: `Id (Guid)`, `Quantity (int)`, `ItemId (Guid?)`, `FlowerTemplateId (Guid?)`, `DecorId (Guid?)`, `ItemName (string?)`, `FlowerTemplateName (string?)`. The `ItemName` and `FlowerTemplateName` fields carry the joined display name so the Godot client does not need a second request.

3. Create `IGardenService` in `Application/Interfaces/`. Declare five methods, all returning the standard `(ApiResponse<T>? Success, ApiError? Error)` tuple:
   - `GetOrCreateGardenAsync(string userId)` → `GardenStateDto`
   - `PlantFlowerAsync(string userId, string plotId, PlantRequest request)` → `PlotDto`
   - `CareForFlowerAsync(string userId, string plotId, CareRequest request)` → `CareResponseDto`
   - `HarvestFlowerAsync(string userId, string plotId)` → `HarvestRewardDto`

4. Create `IInventoryService` in `Application/Interfaces/`. Declare one method: `GetInventoryAsync(string userId)` → `InventoryDto`.

5. Add all new string constants to `Application/Helpers/Constant.cs`:
   - Under `Constant.Success`: `GardenRetrieved`, `FlowerPlanted`, `CareDone`, `FlowerHarvested`, `InventoryRetrieved`.
   - Under `Constant.Error`: `GardenNotFound`, `PlotNotFound`, `PlotOccupied`, `PlotEmpty`, `FlowerTemplateNotInInventory`, `InsufficientItem`, `CareOnCooldown`, `InvalidPlotId`, `InvalidFlowerTemplateId` (already exists — reuse), `InvalidCareAction`, `InventoryNotFound`, `HarvestFailed`.
   - Under `Constant.Validation`: `FlowerTemplateIdRequired`, `CareActionRequired`, `InvalidCareActionValue`.

## Success Criteria

- `dotnet build` on the `Application` project produces zero errors.
- `IGardenService` has exactly four method signatures.
- `IInventoryService` has exactly one method signature.
- All DTO classes have only public properties with `{ get; set; }` — no business logic.
- `Constant.cs` has no duplicate keys — run `grep` for the new constant names to confirm uniqueness.

## Risks

- `CareRequest.Action` is typed as `CareAction` (Domain enum) — this is a Domain import inside Application DTOs, which is allowed by the Clean Architecture rule "Application imports Domain only". Confirm this does not accidentally import an Infrastructure type.
- `PlantRequest.FlowerTemplateId` is a `string` to defer Guid parsing to the validator and service; ensure the FluentValidation rule in Phase 5 emits a clear message when the string is not a valid Guid.
