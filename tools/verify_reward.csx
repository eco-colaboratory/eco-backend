using Application.Services;
var svc = new RewardCalculationService();
var cases = new[] { 24, 25, 49, 50, 74, 75, 100 };
foreach (var m in cases) {
    var r = svc.Calculate(m);
    var desc = r.Count == 0 ? "[]" : string.Join(", ", r.Select(x => $"{x.ItemName}x{x.Quantity}"));
    Console.WriteLine($"{m,4} min → {desc}");
}
