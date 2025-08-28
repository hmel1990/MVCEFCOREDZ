using Microsoft.EntityFrameworkCore;
using MVCEFCOREDZ.Models;

namespace MVCEFCOREDZ.Data
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
        {
        }
        public DbSet<Book> Books { get; set; }
        public DbSet<Coments> Coments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Coments>()
                .Property(c => c.PostedDate)
                .HasDefaultValueSql("GETDATE()");
        }
    }
}
