using Movie.Core.Models;

namespace Movie.Core.DomainContracts
{
    public interface IGenreRepository
    {
        Task<IReadOnlyList<Genre>> GetAllAsync();
        Task<Genre?> GetAsync(int id);
    }
}