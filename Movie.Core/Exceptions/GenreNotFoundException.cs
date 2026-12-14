namespace Movie.Core.Exceptions
{
    public class GenreNotFoundException(int genreId)
        : Exception($"Genren med id {genreId} finns inte.");
}