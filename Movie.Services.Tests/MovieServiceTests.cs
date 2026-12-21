using Moq;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs;
using Movie.Core.Exceptions;
using Movie.Core.Models;
using Movie.Services;
using System.Security.Cryptography.X509Certificates;

namespace Movie.Services.Tests
{
    public class MovieServiceTests
    {
        // [Fact] markerar att metoden är ett test. Test Explorer hittar den och kan köra den.
        [Fact]
        //Namnet på metoden förljer mönstret Metod_Situation_FörväntatResultat, för att snabbt kunna förstå vad som gick fel om testet misslyckas.
        public async Task GetTaskAsync_WhenMoviesExist_ReturnsAllMoviesAsDTOs()
        {
            // ---------- Arrange: förbered allt testet behöver ----------
            // Testdata: 2 filmer som "repositoryt" ska låtsas hämta från databasen. 
            // Genre måste sättas, eftersom ToDto() läser movie.Genre.Name.
            // Utan den kraschar mappningen med NullReferenceException.
            var genre = new Genre { Id = 1, Name = "Drama" };
            var movies = new List<Movies>
            {
                new Movies { Id = 1, Title = "Film A", Year = 2001, Duration = 90, GenreId = 1, Genre = genre },
                new Movies { Id = 2, Title = "Film B", Year = 2002, Duration = 100, GenreId = 1, Genre = genre }
            };

            //Mock<T> skapar ett låtsasobject som implementerar interfacet T, men där inga metoder gör något förrän vi säger det.
            var movieRepoMock = new Mock<IMovieRepository>();
            movieRepoMock
                .Setup(r => r.GetAllAsync())             // Setup säger vad mocken ska göra när en viss metod anropas.
                .ReturnsAsync(movies);             // ReturnsAsync används för async-metoder: den svarar med ett färdigt Task som innehåller vår testlista, i stället för att fråga en databas.

            var unitOfWorkMock = new Mock<IUnitOfWork>(); // En mock av Unit of Work. När servicen läser unitOfWork.Movies ska den få vårt låtsasrepository.
            unitOfWorkMock
                .Setup(u => u.Movies)
                .Returns(movieRepoMock.Object);             // .Object är själva låtsasobjektet. Mock<T> är bara verktyget som styr det.

            // Servicen som testas. Den får mocken i stället för en riktig UnitOfWork och märker ingen skillnad, eftersom båda implementerar IUnitOfWork.
            var service = new MovieService(unitOfWorkMock.Object);

            // ---------- Act: anropa metoden som testas, en gång ----------
            var result = await service.GetAllAsync();

            // ---------- Assert: kontrollera resultatet ----------
            // Assert.Equal(förväntat, faktiskt) misslyckas om värdena skiljer sig. Rätt antal filmer kom tillbaka:
            Assert.Equal(2, result.Count);

            // Mappningen till DTO gjordes rätt för den första filmen:
            Assert.Equal(1, result[0].Id);
            Assert.Equal("Film A", result[0].Title);
            Assert.Equal("Drama", result[0].Genre);

            // Och den andra filmen kom också med:
            Assert.Equal("Film B", result[1].Title);
        }

        [Fact]
        public async Task GetAsync_WhenMovieExist_ReturnsAMovieDto()
        {
            // ---------- Arrange: förbered allt testet behöver ----------
            var genre = new Genre { Id = 1, Name = "Drama" };
            var movies = new List<Movies>
            {
                new Movies { Id = 1, Title = "Film A", Year = 2001, Duration = 90, GenreId = 1, Genre = genre },
                new Movies { Id = 2, Title = "Film B", Year = 2002, Duration = 100, GenreId = 1, Genre = genre }
            };

            var movieRepoMock = new Mock<IMovieRepository>();
            movieRepoMock
                .Setup(mr => mr.GetAsync(1))
                .ReturnsAsync(movies[0]);

            var unitOfWorkMock = new Mock<IUnitOfWork>();
            unitOfWorkMock
                .Setup(u => u.Movies)
                .Returns(movieRepoMock.Object);

            var service = new MovieService(unitOfWorkMock.Object);

            // ---------- Act: anropa metoden som testas, en gång ----------
            var result = await service.GetAsync(1);

            // ---------- Assert: kontrollera resultatet ----------
            Assert.Equal("Film A", result.Title);
            Assert.Equal(2001, result.Year);
            Assert.Equal("Drama", result.Genre);
        }

        [Fact]
        public async Task GetAsync_WhenMovieDoesntExist_ThrowsNotFoundException()
        {
            // ---------- Arrange: förbered allt testet behöver ----------
            var genre = new Genre();
            var movies = new List<Movies>();

            var movieRepoMock = new Mock<IMovieRepository>();
            movieRepoMock
                .Setup(mr => mr.GetAsync(100)) //movieId = 100
                .ReturnsAsync((Movies?)null);

            var unitOfWorkMock = new Mock<IUnitOfWork>();
            unitOfWorkMock
                .Setup(u => u.Movies)
                .Returns(movieRepoMock.Object);

            var service = new MovieService(unitOfWorkMock.Object);

            // ---------- Act + Assert
            var ex = await Assert.ThrowsAsync<NotFoundException>(() =>  service.GetAsync(100));

            Assert.Contains("100", ex.Message);
        }


    }
}
