using Microsoft.EntityFrameworkCore;

namespace WebApiNetCore5.Models
{
    public class MoviesDbContext : DbContext
    {
        public DbSet<Movie> Movies => Set<Movie>();

        public MoviesDbContext(DbContextOptions<MoviesDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Movie>().ToTable("Movie");
            // La colonna della tabella e' SMALLDATETIME
            modelBuilder.Entity<Movie>().Property(m => m.ReleaseDate).HasColumnType("smalldatetime");
        }
    }
}
