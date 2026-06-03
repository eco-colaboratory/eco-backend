namespace Infrastructure.Data
{
    public class Seeder
    {
        public static Task SeedAsync(AppDbContext context)
        {
            // Seed data removed — all reference data (flower templates, items, synergies, decors)
            // and test users must be added manually via Swagger or admin panel.
            return Task.CompletedTask;
        }
    }
}
