using MediaPlayer.Classes;
using Microsoft.EntityFrameworkCore;

namespace MediaPlayer.Model
{
    public class MediaPlayerContext : DbContext
    {
        public DbSet<MainFolder> MainFolders { get; set; } = null!;

        public DbSet<RadioStationDB> MyRadioStations { get; set; } = null!;

        public MediaPlayerContext()
        {
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=mediaplayer.db");
        }
    }
}
