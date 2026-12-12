namespace Movie.Core.DTOs
{
    public class PagedResult<T>
    {
        public IReadOnlyList<T> Items { get; init; } = [];
        public int TotalItems { get; init; }
        public int CurrentPage { get; init; }
        public int PageSize { get; init; }

        public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);
    }
}