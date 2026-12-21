namespace Movie.Core.Exceptions
{
    public class BudgetLimitExceededException(int movieID)
        : BusinessRuleException($"The movie with id = {movieID} is a documentary and cannot have a budget exceeding 1 000 000 kr.");
    
}
