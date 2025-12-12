using Library.Domain.Entities;
using Library.Domain.Ports.Out;
using Library.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

public class BookDeactivationRepository : Repository<BookDeactivation>, IBookDeactivationRepository
{
    public BookDeactivationRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<BookDeactivation?> GetByBookIdAsync(int bookId)
    {
        return await _dbSet
            .Include(d => d.Book)
            .Include(d => d.Liquidation)
            .FirstOrDefaultAsync(d => d.BookId == bookId);
    }

    public async Task<IEnumerable<BookDeactivation>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .Include(d => d.Book)
            .Include(d => d.Liquidation)
            .OrderByDescending(d => d.DeactivationDate)
            .ToListAsync();
    }

    public override async Task<BookDeactivation?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(d => d.Book)
            .Include(d => d.Liquidation)
            .FirstOrDefaultAsync(d => d.Id == id);
    }
}
