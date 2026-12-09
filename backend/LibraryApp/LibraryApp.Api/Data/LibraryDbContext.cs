using LibrariesSystem.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LibrariesSystem.Api.Data;

public class LibrariesSystemDbContext(DbContextOptions<LibrariesSystemDbContext> options) : DbContext(options)
{
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Literature> Literature => Set<Literature>();
    public DbSet<LiteratureGenre> LiteratureGenres => Set<LiteratureGenre>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>().Property(x => x.AuthorId).HasColumnName("Id");
        modelBuilder.Entity<Author>().Property(x => x.FirstName).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<Author>().Property(x => x.LastName).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<Author>().Property(x => x.MiddleName).HasMaxLength(100);
        modelBuilder.Entity<Genre>().Property(x => x.Name).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<Genre>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Literature>().Property(x => x.Title).HasMaxLength(250).IsRequired();
        modelBuilder.Entity<Literature>().HasIndex(x => x.Title).IsUnique();
        modelBuilder.Entity<LiteratureGenre>().HasKey(x => new { x.LiteratureId, x.GenreId });
        modelBuilder.Entity<LiteratureGenre>().HasOne(x => x.Literature).WithMany(x => x.LiteratureGenres).HasForeignKey(x => x.LiteratureId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<LiteratureGenre>().HasOne(x => x.Genre).WithMany(x => x.LiteratureGenres).HasForeignKey(x => x.GenreId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Literature>().HasOne(x => x.Author).WithMany(x => x.Literature).HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<AppUser>().Property(x => x.UserName).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<AppUser>().HasIndex(x => x.UserName).IsUnique();
        modelBuilder.Entity<AppUser>().Property(x => x.PasswordHash).IsRequired();
        modelBuilder.Entity<AppUser>().Property(x => x.Role).HasMaxLength(20).IsRequired();
    }
}
