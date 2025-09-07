using Microsoft.EntityFrameworkCore;

namespace VideoGameApi.Data
{
    public class VideoGameDbContext(DbContextOptions<VideoGameDbContext> options) : DbContext(options)
    {
        public virtual DbSet<VideoGame> VideoGames => Set<VideoGame>();

        protected override void OnModelCreating(ModelBuilder modelbuilder)
        {
            base.OnModelCreating(modelbuilder);
            modelbuilder.Entity<VideoGame>().HasData(
                new VideoGame
                {
                    Id = 1,
                    Title = "Spider Man",
                    Platform = "PS5",
                    Developer = "Insomaniac Game",
                    Publisher = "Sony Entertainment"
                },
                new VideoGame
                {
                    Id = 2,
                    Title = "Cyperpunk 2077",
                    Platform = "PC",
                    Developer = "CD Project Red",
                    Publisher = "CD Project"
                },
                new VideoGame
                {
                    Id = 3,
                    Title = "NFS",
                    Platform = "PS5",
                    Developer = "NFS Games",
                    Publisher = "NFS"
                },
                new VideoGame
                {
                    Id = 4,
                    Title = "GTA VI",
                    Platform = "PS5",
                    Developer = "Rockstar",
                    Publisher = "Rockstar Games"
                }
            );
        }

    }
}
