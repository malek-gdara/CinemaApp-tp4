using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Movie> Movies => Set<Movie>();
        public DbSet<Genre> Genres => Set<Genre>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            // 1. Configuration explicite de la relation 1-N (API Fluent)
            mb.Entity<Movie>()
                .HasOne(m => m.Genre)
                .WithMany(g => g.Movies)
                .HasForeignKey(m => m.GenreId)
                .OnDelete(DeleteBehavior.Restrict);

            // 2. Seed des Genres depuis le fichier JSON
            var path = Path.Combine(AppContext.BaseDirectory, "Data", "Seed", "genres.json");
            var genres = JsonSerializer.Deserialize<List<Genre>>(
                File.ReadAllText(path),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? new List<Genre>();

            mb.Entity<Genre>().HasData(genres);

            // 3. Seed des Films en utilisant uniquement les clés étrangères (GenreId)
            var actionId = Guid.Parse("84ca0bcd-082c-49cb-aa77-ea2f1f5f8285");
            var sciFiId = Guid.Parse("3f2b8c4e-5a1d-4e7b-9c60-1d2e3f4a5b6c");

            mb.Entity<Movie>().HasData(
                new Movie { Id = 1, Name = "Inception", GenreId = sciFiId, IsAvailable = true },
                new Movie { Id = 2, Name = "Gladiator", GenreId = actionId, IsAvailable = true },
                new Movie { Id = 3, Name = "Interstellar", GenreId = sciFiId, IsAvailable = true }
            );
        }
    }
}