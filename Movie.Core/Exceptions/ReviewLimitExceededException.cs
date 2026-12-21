namespace Movie.Core.Exceptions
{
    public class ReviewLimitExceededException()
        : BusinessRuleException("En film får inte ha fler än 10 reviews!");
}
