namespace Movie.Core.Exceptions
{
    public class ActorLimitExceededException(int movieId)
    : BusinessRuleException($"Filmen med id {movieId} är en dokumentärfilm och kan inte ha fler än 10 actors.");
}
