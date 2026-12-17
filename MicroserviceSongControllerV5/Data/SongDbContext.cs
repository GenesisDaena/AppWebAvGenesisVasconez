using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Data;

// Contexto de Entity Framework Core para la base de datos BDD_PoliMusic_Song.
public class SongDbContext : DbContext
{
    public SongDbContext(DbContextOptions<SongDbContext> options) : base(options)
    {
    }

    // Canciones almacenadas en la tabla TBL_SONG.
    public DbSet<Song> Songs => Set<Song>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Mapeo de la entidad Song a la estructura existente de la tabla TBL_SONG.
        modelBuilder.Entity<Song>(entity =>
        {
            entity.ToTable("TBL_SONG");
            entity.HasKey(s => s.Id).HasName("PK_TBL_SONG_MS");

            entity.Property(s => s.Id)
                .HasColumnName("ID_SONG")
                .ValueGeneratedOnAdd();

            entity.Property(s => s.Name)
                .HasColumnName("SONG_NAME")
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsRequired();

            entity.Property(s => s.Path)
                .HasColumnName("SONG_PATH")
                .HasMaxLength(255)
                .IsUnicode(false)
                .IsRequired();

            entity.Property(s => s.Plays)
                .HasColumnName("PLAYS");
        });
    }
}
