using Microsoft.EntityFrameworkCore;

namespace ArtLife.Data
{
    public class ArtLifeDbContext : DbContext
    {
        public ArtLifeDbContext(DbContextOptions<ArtLifeDbContext> options)
            : base(options)
        {
        }

        public DbSet<Artwork> Artworks { get; set; } = null!;
    }
}