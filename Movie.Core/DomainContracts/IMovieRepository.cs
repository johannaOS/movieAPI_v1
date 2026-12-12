using Movie.Core.Models;

namespace Movie.Core.DomainContracts
{
    //beskriver vilka operationer en film-repository ska kunna utföra. Task<>: för operationer som pratar med databasen. Void för objekt i minnet.
    //Spara till databas sker i "SaveChanges" i UnitOfWork.CompleteAsync()
    public interface IMovieRepository
    {
        Task <IEnumerable<Movies>> GetAllAsync();
        Task <Movies?> GetAsync (int id);
        Task<bool> AnyAsync(int id);
        void Add(Movies movie);
        void Update(Movies movie);
        void Remove(Movies movie);
        Task<IReadOnlyList<Movies>> GetPagedAsync(int page, int pageSize);
        Task<int> CountAsync();
    }
}
