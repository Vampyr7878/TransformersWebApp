using Microsoft.EntityFrameworkCore;

namespace TransformersWebApp.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Accessory> Accessories { get; set; }
        public DbSet<Character> Characters { get; set; }
        public DbSet<Checklist> Checklists { get; set; }
        public DbSet<Figure> Figures { get; set; }
        public DbSet<Faction> Factions { get; set; }
        public DbSet<FigureMode> FigureModes { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Mode> Modes { get; set; }
        public DbSet<Picture> Pictures { get; set; }
        public DbSet<TechSpec> TechSpecs { get; set; }
        public DbSet<Toyline> Toylines { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
