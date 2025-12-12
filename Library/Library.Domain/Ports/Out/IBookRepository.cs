using Library.Domain.Entities;

namespace Library.Domain.Ports.Out;

public interface IBookRepository : IRepository<Book>
{
    Task<Book?> GetByISBNAsync(string isbn);
    Task<IEnumerable<Book>> GetAvailableBooksAsync();
    Task<IEnumerable<Book>> SearchByTitleOrAuthorAsync(string searchTerm);
}
