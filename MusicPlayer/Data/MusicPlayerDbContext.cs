
using Microsoft.EntityFrameworkCore;
using MusicPlayer.Models;

namespace MusicPlayer.Data;

public class MusicPlayerDbContext : DbContext
{
    public MusicPlayerDbContext(
        DbContextOptions<MusicPlayerDbContext> options)
        : base(options)
    {
    }

    public DbSet<Track> Tracks => Set<Track>();

    public DbSet<AudioFile> AudioFiles => Set<AudioFile>();

    public DbSet<Playlist> Playlists => Set<Playlist>();

    public DbSet<PlaylistTrack> PlaylistTracks => Set<PlaylistTrack>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Tracks
        modelBuilder.Entity<Track>(entity =>
        {
            entity.ToTable("tracks");

            entity.HasKey(t => t.Id);

            entity.Property(t => t.Id)
                .HasColumnName("id");

            entity.Property(t => t.Title)
                .HasColumnName("title")
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(t => t.Artist)
                .HasColumnName("artist")
                .HasMaxLength(200);

            entity.Property(t => t.Album)
                .HasColumnName("album")
                .HasMaxLength(200);

            entity.Property(t => t.Duration)
                .HasColumnName("duration")
                .HasColumnType("interval");

            entity.Property(t => t.DateAdded)
                .HasColumnName("date_added")
                .HasColumnType("timestamp with time zone");

            entity.HasIndex(t => t.Title)
                .HasDatabaseName("idx_tracks_title");

            entity.HasIndex(t => t.Artist)
                .HasDatabaseName("idx_tracks_artist");
        });

        // AudioFiles
        modelBuilder.Entity<AudioFile>(entity =>
        {
            entity.ToTable("audio_files");

            entity.HasKey(a => a.Id);

            entity.Property(a => a.Id)
                .HasColumnName("id");

            entity.Property(a => a.TrackId)
                .HasColumnName("track_id");

            entity.Property(a => a.FileName)
                .HasColumnName("file_name")
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(a => a.FilePath)
                .HasColumnName("file_path")
                .HasColumnType("text")
                .IsRequired();

            entity.Property(a => a.Extension)
                .HasColumnName("extension")
                .HasMaxLength(10)
                .IsRequired();

            entity.Property(a => a.SizeBytes)
                .HasColumnName("size_bytes");

            entity.Property(a => a.Format)
                .HasColumnName("format")
                .HasConversion<string>()
                .HasMaxLength(10);

            entity.HasOne(a => a.Track)
                .WithOne(t => t.AudioFile)
                .HasForeignKey<AudioFile>(a => a.TrackId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Playlists
        modelBuilder.Entity<Playlist>(entity =>
        {
            entity.ToTable("playlists");

            entity.HasKey(p => p.Id);

            entity.Property(p => p.Id)
                .HasColumnName("id");

            entity.Property(p => p.Name)
                .HasColumnName("name")
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(p => p.DateCreated)
                .HasColumnName("date_created")
                .HasColumnType("timestamp with time zone");

            entity.Property(p => p.DateModified)
                .HasColumnName("date_modified")
                .HasColumnType("timestamp with time zone");
        });

        // PlaylistTracks
        modelBuilder.Entity<PlaylistTrack>(entity =>
        {
            entity.ToTable("playlist_tracks");

            entity.HasKey(pt => new { pt.PlaylistId, pt.TrackId });

            entity.Property(pt => pt.PlaylistId)
                .HasColumnName("playlist_id");

            entity.Property(pt => pt.TrackId)
                .HasColumnName("track_id");

            entity.Property(pt => pt.Position)
                .HasColumnName("position");

            entity.Property(pt => pt.AddedAt)
                .HasColumnName("added_at")
                .HasColumnType("timestamp with time zone");

            entity.HasOne(pt => pt.Playlist)
                .WithMany(p => p.PlaylistTracks)
                .HasForeignKey(pt => pt.PlaylistId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(pt => pt.Track)
                .WithMany(t => t.PlaylistTracks)
                .HasForeignKey(pt => pt.TrackId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(pt => pt.TrackId)
                .HasDatabaseName("idx_playlist_tracks_track");
        });
    }
}
