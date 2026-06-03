# Phase 5: API Layer

## Layer
`API/Controllers/`, `API/FluentValidation/`, `API/Program.cs`. Imports Application interfaces and DTOs only.

## Files

| File Path | Layer | New / Modify |
|---|---|---|
| `API/Controllers/GardenController.cs` | API | New |
| `API/Controllers/InventoryController.cs` | API | New |
| `API/FluentValidation/PlantRequestValidator.cs` | API | New |
| `API/FluentValidation/CareRequestValidator.cs` | API | New |
| `API/Program.cs` | API | Modify |

## Steps

1. Add `public static class Roles { public const string Player = "Player"; }` to the existing `Constant` class — verify the string matches the JWT role claim value issued in `AuthService`. Then create `GardenController` at route `api/garden`. Apply `[Authorize(Roles = Constant.Roles.Player)]` (never the magic string literal `"Player"`). Extract `userId` from `User.FindFirst("id")?.Value` at the top of every action and return `Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId))` if absent — matching the identical pattern in `AuthController`. Declare four actions:
   - `GET /` → `GetGarden()` calls `_gardenService.GetOrCreateGardenAsync(userId)`, returns 200 always (garden is auto-created).
   - `POST /plots/{plotId}/plant` → `PlantFlower(string plotId, [FromBody] PlantRequest request)` calls `PlantFlowerAsync`, returns 200 on success, `StatusCode(errorResponse.Code ?? 400, errorResponse)` on error.
   - `POST /plots/{plotId}/care` → `CareForFlower(string plotId, [FromBody] CareRequest request)` calls `CareForFlowerAsync`, same error dispatch.
   - `POST /plots/{plotId}/harvest` → `HarvestFlower(string plotId)` calls `HarvestFlowerAsync`, same error dispatch.

2. Create `InventoryController` at route `api/inventory`. Apply `[Authorize(Roles = Constant.Roles.Player)]` at the class level. One action: `GET /` → `GetInventory()` calls `_inventoryService.GetInventoryAsync(userId)`, returns 200 on success. Use the same `StatusCode(errorResponse.Code ?? 400, errorResponse)` dispatch pattern.

3. Create `PlantRequestValidator` implementing `AbstractValidator<PlantRequest>`:
   - `RuleFor(x => x.FlowerTemplateId).NotEmpty().WithMessage(Constant.Validation.FlowerTemplateIdRequired)`.
   - Add a `.Must(id => Guid.TryParse(id, out _)).WithMessage(Constant.Error.InvalidFlowerTemplateId)` rule when the field is not empty.

4. Create `CareRequestValidator` implementing `AbstractValidator<CareRequest>`:
   - `RuleFor(x => x.Action).IsInEnum().WithMessage(Constant.Validation.InvalidCareActionValue)`.

5. Update `Program.cs` DI registrations. In the repository registration block, add:
   ```
   builder.Services.AddScoped<IUserGardenRepository, UserGardenRepository>();
   builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
   ```
   In the service registration block, add:
   ```
   builder.Services.AddScoped<IGardenService, GardenService>();
   builder.Services.AddScoped<IInventoryService, InventoryService>();
   ```
   In the FluentValidation registration block, add:
   ```
   builder.Services.AddTransient<IValidator<PlantRequest>, PlantRequestValidator>();
   builder.Services.AddTransient<IValidator<CareRequest>, CareRequestValidator>();
   ```
   Also update the `UnitOfWork` constructor DI — since `UnitOfWork` is constructor-injected and the new repos are registered as `IUserGardenRepository` / `IInventoryRepository`, no change is needed beyond the `AddScoped` lines (ASP.NET Core DI resolves by type automatically).

## Success Criteria
- `dotnet build` on the entire solution produces zero errors.
- `curl -H "Authorization: Bearer <token>" https://localhost:5001/api/garden` returns HTTP 200 with `{ isSuccess: true, data: { gardenId: ..., plots: [...] } }` for a user with no existing garden.
- `curl -X POST -H "Authorization: Bearer <token>" -H "Content-Type: application/json" -d '{"flowerTemplateId":""}' https://localhost:5001/api/garden/plots/{anyId}/plant` returns HTTP 400 with the FluentValidation error for empty `flowerTemplateId` (validation fires before the controller body runs).
- `curl https://localhost:5001/api/inventory` without a token returns HTTP 401.
- `curl -H "Authorization: Bearer <token>" https://localhost:5001/api/inventory` returns HTTP 200 with `{ isSuccess: true, data: { items: [...] } }`.
- Swagger UI at `/swagger` shows `GardenController` and `InventoryController` endpoints grouped correctly.

## Risks
- The `[Authorize(Roles = "Player")]` class-level attribute means admin/superadmin tokens will receive 403 from the garden endpoints. This is intentional — admins do not have gardens. Document this in the controller XML summary comment.
- `CareRequest.Action` bound from JSON as an integer or string enum depends on how `System.Text.Json` is configured. Verify that the existing `AddControllers()` call does not add custom enum converters that break the `IsInEnum()` validator — test with both `0` and `"Water"` JSON values.
- `PlantRequestValidator` calling `Guid.TryParse` in a `.Must()` rule may not produce the exact error message style matching other validators. Prefer a consistent format with the existing pattern (seen in `AddItemValidator`).
