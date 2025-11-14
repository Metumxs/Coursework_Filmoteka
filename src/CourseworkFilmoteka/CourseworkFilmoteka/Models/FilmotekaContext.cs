using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CourseworkFilmoteka.Models;

public partial class FilmotekaContext : DbContext
{
    public FilmotekaContext(DbContextOptions<FilmotekaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Actor> Actors { get; set; }

    public virtual DbSet<Director> Directors { get; set; }

    public virtual DbSet<Genre> Genres { get; set; }

    public virtual DbSet<Movie> Movies { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Actor>(entity =>
        {
            entity.HasKey(e => e.ActorId).HasName("Actor_pkey");

            entity.ToTable("Actor");

            entity.HasIndex(e => e.FullName, "Actor_FullName_key").IsUnique();

            entity.Property(e => e.ActorId).UseIdentityAlwaysColumn();
            entity.Property(e => e.FullName).HasMaxLength(255);
        });

        modelBuilder.Entity<Director>(entity =>
        {
            entity.HasKey(e => e.DirectorId).HasName("Director_pkey");

            entity.ToTable("Director");

            entity.HasIndex(e => e.FullName, "Director_FullName_key").IsUnique();

            entity.Property(e => e.DirectorId).UseIdentityAlwaysColumn();
            entity.Property(e => e.FullName).HasMaxLength(255);
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(e => e.GenreId).HasName("Genre_pkey");

            entity.ToTable("Genre");

            entity.HasIndex(e => e.Name, "Genre_Name_key").IsUnique();

            entity.Property(e => e.GenreId).UseIdentityAlwaysColumn();
            entity.Property(e => e.Name).HasMaxLength(255);
        });

        modelBuilder.Entity<Movie>(entity =>
        {
            entity.HasKey(e => e.MovieId).HasName("Movie_pkey");

            entity.ToTable("Movie");

            entity.Property(e => e.MovieId).UseIdentityAlwaysColumn();
            entity.Property(e => e.OriginalTitle).HasMaxLength(255);
            entity.Property(e => e.PosterUrl).HasMaxLength(1024);
            entity.Property(e => e.Title).HasMaxLength(255);

            entity.HasMany(d => d.Actors).WithMany(p => p.Movies)
                .UsingEntity<Dictionary<string, object>>(
                    "MovieActor",
                    r => r.HasOne<Actor>().WithMany()
                        .HasForeignKey("ActorId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_MovieActor_Actor"),
                    l => l.HasOne<Movie>().WithMany()
                        .HasForeignKey("MovieId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_MovieActor_Movie"),
                    j =>
                    {
                        j.HasKey("MovieId", "ActorId").HasName("MovieActor_pkey");
                        j.ToTable("MovieActor");
                    });

            entity.HasMany(d => d.Directors).WithMany(p => p.Movies)
                .UsingEntity<Dictionary<string, object>>(
                    "MovieDirector",
                    r => r.HasOne<Director>().WithMany()
                        .HasForeignKey("DirectorId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_MovieDirector_Director"),
                    l => l.HasOne<Movie>().WithMany()
                        .HasForeignKey("MovieId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_MovieDirector_Movie"),
                    j =>
                    {
                        j.HasKey("MovieId", "DirectorId").HasName("MovieDirector_pkey");
                        j.ToTable("MovieDirector");
                    });

            entity.HasMany(d => d.Genres).WithMany(p => p.Movies)
                .UsingEntity<Dictionary<string, object>>(
                    "MovieGenre",
                    r => r.HasOne<Genre>().WithMany()
                        .HasForeignKey("GenreId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_MovieGenre_Genre"),
                    l => l.HasOne<Movie>().WithMany()
                        .HasForeignKey("MovieId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_MovieGenre_Movie"),
                    j =>
                    {
                        j.HasKey("MovieId", "GenreId").HasName("MovieGenre_pkey");
                        j.ToTable("MovieGenre");
                    });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
