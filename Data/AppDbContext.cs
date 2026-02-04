using Hello_world_1245.Models;
using Microsoft.EntityFrameworkCore;

namespace Hello_world_1245.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<StudentDto> Students { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudentDto>(entity => { entity.HasKey(e => e.Id); });
        }
    }
}
