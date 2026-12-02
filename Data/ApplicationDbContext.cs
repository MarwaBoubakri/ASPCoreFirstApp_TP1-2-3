using Microsoft.EntityFrameworkCore;
using ASPCoreFirstApp.Models;
using System.Text.Json;
namespace ASPCoreFirstApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options){}

        public DbSet<Movie> Movies { get; set; }
        public DbSet<Genre> Genres { get; set; }
        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);
            
            mb.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Action" },
                new Genre { Id = 2, Name = "Drame" },
                new Genre { Id = 3, Name = "Comédie" }
            );

            mb.Entity<Movie>()
                .HasOne(m => m.Genre)
                .WithMany(g => g.Movies)
                .HasForeignKey(m => m.GenreId)
                .OnDelete(DeleteBehavior.Restrict);
    
        
            var path = Path.Combine(
                AppContext.BaseDirectory,
                "Data",
                "Seed",
                "genres.json"
            );

            var genres = JsonSerializer.Deserialize<List<Genre>>(
                File.ReadAllText(path),
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
            ) ?? new List<Genre>();

            mb.Entity<Genre>().HasData(genres);


            mb.Entity<Movie>().HasData(
                new Movie
                {
                    Id = 9,
                    Name = "Inception",
                    GenreId = 4,
                    IsAvailable = true
                },
                new Movie
                {
                    Id = 10,
                    Name = "Gladiator",
                    GenreId = 6,
                    IsAvailable = true
                },
                new Movie
                {
                    Id = 11,
                    Name = "Interstellar",
                    GenreId = 4,
                    IsAvailable = true
                }
            );
        }
            
        }
    }
