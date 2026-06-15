# Daily Task — Stable GUIDs

These GUIDs are seeded in `Infrastructure/Data/Seeder.cs` and must match the
`TASK_IDS` dictionary in `services/DailyTaskService.gd` in the Godot client.
Changing any GUID requires updating both sides simultaneously.

| Key (Godot)        | GUID                                     | Title                    | Cycle  | Type         |
|--------------------|------------------------------------------|--------------------------|--------|--------------|
| `water_daily`      | `a0000000-da11-0001-0001-000000000001`   | Tưới cây 3 lần           | DAILY  | GARDEN_CARE  |
| `fertilize_daily`  | `a0000000-da11-0001-0001-000000000002`   | Bón phân 2 lần           | DAILY  | GARDEN_CARE  |
| `harvest_daily`    | `a0000000-da11-0001-0001-000000000003`   | Thu hoạch 2 bông hoa     | DAILY  | HARVEST      |
| `focus_daily`      | `a0000000-da11-0001-0001-000000000004`   | Hoàn thành 1 phiên Focus | DAILY  | FOCUS_SESSION|
| `online_daily`     | `a0000000-da11-0001-0001-000000000005`   | Online 30 phút           | DAILY  | ONLINE_TIME  |
| `care_weekly`      | `a0000000-da11-0002-0001-000000000001`   | Chăm sóc cây 10 lần      | WEEKLY | GARDEN_CARE  |
| `harvest_weekly`   | `a0000000-da11-0002-0001-000000000002`   | Thu hoạch 5 bông hoa     | WEEKLY | HARVEST      |
| `focus_weekly`     | `a0000000-da11-0002-0001-000000000003`   | Hoàn thành 3 phiên Focus | WEEKLY | FOCUS_SESSION|
