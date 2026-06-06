namespace Infrastructure.Data
{
    public class Seeder
    {
        public static Task SeedAsync(AppDbContext _)
        {
            // All reference data (flower templates, items, synergies, decors)
            // is managed via admin API endpoints — do not seed here.
            return Task.CompletedTask;
        }
    }
}
