using Microsoft.EntityFrameworkCore;
using GymAppEF.Models;

namespace GymAppEF.Database
{
    public class GymDbContext : DbContext
    {
        public DbSet<Miembro> Miembros { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=gym.db");
        }
    }
}
