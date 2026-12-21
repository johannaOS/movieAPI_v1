namespace Movie.Core.Exceptions
{
    public class TitleAlreadyExistsException(string title) : BusinessRuleException($"Det finns redan en film med titeln '{title}'.")
    {
    }
}
