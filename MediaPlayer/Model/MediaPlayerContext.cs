using MediaPlayer.Classes;
using Microsoft.EntityFrameworkCore;

namespace MediaPlayer.Model
{
    public class MediaPlayerContext : DbContext
    {
        public DbSet<MainFolder> MainFolders { get; set; } = null!;

        public DbSet<RadioStation> RadioStations { get; set; } = null!;

        public DbSet<Album> Albums { get; set; } = null!;

        public DbSet<Track> Tracks { get; set; } = null!;

        public DbSet<Playlist> Playlists { get; set; } = null!;

        public DbSet<TracksInPlaylist> TracksInPlaylists { get; set; } = null!;

        public DbSet<EqualizerCustomPreset> EqualizerCustomPresets { get; set; } = null!;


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
