namespace Movie.Core.Exceptions
{
    public class NotFoundException(string itemMissing, int id) : Exception($"Objektet {itemMissing} med id {id} kunde inte hittas.");
}
