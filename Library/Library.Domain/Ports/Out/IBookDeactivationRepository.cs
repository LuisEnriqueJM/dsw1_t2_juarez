using Library.Domain.Entities;

namespace Library.Domain.Ports.Out;

public interface IBookDeactivationRepository : IRepository<BookDeactivation>
{
    Task<BookDeactivation?> GetByBookIdAsync(int bookId);
    Task<IEnumerable<BookDeactivation>> GetAllWithDetailsAsync();
}
