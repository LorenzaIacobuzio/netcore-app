using Microsoft.EntityFrameworkCore;

namespace netcore_app.Data
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
    }
}
