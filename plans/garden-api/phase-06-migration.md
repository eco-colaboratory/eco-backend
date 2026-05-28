# Phase 6: Migration

## Layer
`Infrastructure/Migrations/` — EF Core schema migration only. No business logic.

## Files

| File Path | Layer | New / Modify |
|---|---|---|
| `Infrastructure/Migrations/<timestamp>_AddLastPesticideAt.cs` | Infrastructure | New (generated) |
| `Infrastructure/Migrations/<timestamp>_AddLastPesticideAt.Designer.cs` | Infrastructure | New (generated) |
| `Infrastructure/Migrations/AppDbContextModelSnapshot.cs` | Infrastructure | Modify (auto-updated) |

## Steps

1. Confirm the `Domain` project compiles cleanly with `LastPesticideAt` added (Phase 1 complete) and that no pending uncommitted entity changes exist in other phases. Run `dotnet build` on the full solution before generating the migration.

2. Before generating the migration, add the following unique index configurations to `AppDbContext.OnModelCreating()`:
   ```csharp
   // Prevent duplicate garden per user (race-condition guard in GetOrCreateGardenAsync)
   modelBuilder.Entity<UserGarden>()
       .HasIndex(g => g.UserId)
       .IsUnique();

   // Prevent duplicate inventory rows for same item (upsert safety)
   modelBuilder.Entity<InventoryItem>()
       .HasIndex(ii => new { ii.InventoryId, ii.ItemId })
       .IsUnique()
       .HasFilter("\"ItemId\" IS NOT NULL");  // partial index — only for item rows

   // Global query filter: soft-deleted PlantedFlowers never appear in garden queries
   modelBuilder.Entity<PlantedFlower>()
       .HasQueryFilter(pf => !pf.IsDeleted);
   ```

3. Generate the migration (rename to reflect all changes):
   ```
   dotnet ef migrations add AddGardenManagement --project Infrastructure --startup-project API
   ```
   Inspect the generated `Up()` method — must contain: one `AddColumn` for `last_pesticide_at`, two `CreateIndex` calls (unique on UserGarden.UserId and partial unique on InventoryItem), and no unexpected table changes. If additional columns appear, reconcile entity model with snapshot first.

3. Review the generated `Down()` method to ensure it calls `DropColumn` on `last_pesticide_at` only, making the migration cleanly reversible.

4. Apply the migration to the development database:
   ```
   dotnet ef database update --project Infrastructure --startup-project API
   ```
   Verify via a direct DB query that the `planted_flowers` table has the new column and that all existing rows have `NULL` for `last_pesticide_at` (nullable column, no default needed).

5. Verify the running application starts without EF Core model-mismatch exceptions: launch the API in development mode and check that the startup migration block (`db.Database.MigrateAsync()`) completes without throwing `InvalidOperationException: The model for context 'AppDbContext' has pending changes`.

6. Run the full test suite to confirm no existing tests regress: `dotnet test` from the solution root. Pay attention to any tests that stub `PlantedFlower` — they may need a `LastPesticideAt = null` property set explicitly if a constructor was used.

## Success Criteria
- `dotnet ef migrations list` shows the new migration `AddLastPesticideAt` with status `[applied]` after step 4.
- Direct SQL query `SELECT column_name FROM information_schema.columns WHERE table_name='planted_flowers' AND column_name='last_pesticide_at'` returns one row.
- `dotnet test` exits with zero failures.
- API startup log shows `Database migrated and seeded successfully.` without any EF Core warnings about pending model changes.

## Risks
- If the application has been deployed to a shared staging database between Phase 1 and Phase 6, EF Core will throw on startup until the migration is applied — mitigation: apply the migration immediately after deploying Phase 1 artifacts, or keep Phases 1–6 in a single deployment batch.
- The PostgreSQL `planted_flowers` table name depends on EF Core's pluralization convention. If an explicit `ToTable("PlantedFlowers")` call exists in `OnModelCreating`, the column is added to the correct table; verify by inspecting the generated migration SQL rather than assuming the name.
- Running `dotnet ef database update` against a production database without a backup is unsafe — always snapshot the DB before applying migrations in non-development environments.
