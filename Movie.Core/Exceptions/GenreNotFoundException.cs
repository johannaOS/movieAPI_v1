namespace Movie.Core.Exceptions
{
    public class GenreNotFoundException(int genreId)
    : BusinessRuleException($"Genren med id {genreId} finns inte.");
}

