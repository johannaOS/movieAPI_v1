using Microsoft.EntityFrameworkCore;
using Movie.Core.Models;
using Movie.Data;

namespace Movie.Data.Extensions
{
    public static class SeedData
    {
        public static void SeedDatabase(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<MovieContext>();

            context.Database.Migrate();

            // Skydd mot dubbelseedning
            if (context.Movies.Any())
            {
                return;
            }

            // 1. Genrer (Documentary är obligatorisk)
            var genres = new List<Genre>
            {
                new Genre { Name = "Documentary" },
                new Genre { Name = "Sci-Fi" },
                new Genre { Name = "Thriller" },
                new Genre { Name = "Drama" },
                new Genre { Name = "Komedi" },
                new Genre { Name = "Action" }
            };

            context.Genres.AddRange(genres);
            context.SaveChanges();

            // 2. Skådespelare
            var actors = new List<Actor>
            {
                new Actor { Name = "Anna Lind", BirthYear = 1985 },
                new Actor { Name = "Erik Berg", BirthYear = 1978 },
                new Actor { Name = "Sara Holm", BirthYear = 1990 }
            };

            // 3. Filmer med genre och skådespelare
            var movies = new List<Movies>
            {
                new Movies
                {
                    Title = "Stjärnnatten",
                    Year = 2019,
                    Duration = 120,
                    Genre = genres[1],
                    Actors = new List<Actor> { actors[0], actors[1] }
                },
                new Movies
                {
                    Title = "Skuggan i skogen",
                    Year = 2021,
                    Duration = 95,
                    Genre = genres[2],
                    Actors = new List<Actor> { actors[2] }
                }
            };

            // Lägg till 25 testfilmer för att kunna testa paging
            for (int i = 1; i <= 25; i++)
            {
                movies.Add(new Movies
                {
                    Title = $"Testfilm {i:00}",
                    Year = 1990 + i,
                    Duration = 80 + i * 2,
                    Genre = genres[i % genres.Count]
                });
            }

            context.Actors.AddRange(actors);
            context.Movies.AddRange(movies);
            context.SaveChanges();

            // 4. Detaljer (1:1)
            var details = new List<MovieDetails>
            {
                new MovieDetails
                {
                    Synopsis = "En grupp astronauter upptäcker en signal från rymden.",
                    Language = "Svenska",
                    Budget = 15000000.50m,
                    MovieId = movies[0].Id
                },
                new MovieDetails
                {
                    Synopsis = "En journalist utreder försvinnanden i en liten by.",
                    Language = "Svenska",
                    Budget = 8200000.00m,
                    MovieId = movies[1].Id
                }
            };

            // 5. Recensioner (1:M)
            var reviews = new List<Review>
            {
                new Review
                {
                    ReviewerName = "Jonas",
                    Comment = "Riktigt spännande!",
                    Rating = 5,
                    MovieId = movies[0].Id
                },
                new Review
                {
                    ReviewerName = "Maria",
                    Comment = "Bra stämning men lite segt i mitten.",
                    Rating = 3,
                    MovieId = movies[1].Id
                }
            };

            context.MovieDetails.AddRange(details);
            context.Reviews.AddRange(reviews);
            context.SaveChanges();
        }
    }
}