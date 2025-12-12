using Library.Domain.Entities;
using Library.Domain.Ports.Out;
using Library.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

public class BookLiquidationRepository : Repository<BookLiquidation>, IBookLiquidationRepository
{
    public BookLiquidationRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<BookLiquidation?> GetByDeactivationIdAsync(int deactivationId)
    {
        return await _dbSet
            .Include(l => l.BookDeactivation)
                .ThenInclude(d => d.Book)
            .FirstOrDefaultAsync(l => l.BookDeactivationId == deactivationId);
    }

    public async Task<IEnumerable<BookLiquidation>> GetAllActiveAsync()
    {
        return await _dbSet
            .Include(l => l.BookDeactivation)
                .ThenInclude(d => d.Book)
            .Where(l => l.RemainingStock > 0)
            .OrderByDescending(l => l.LiquidationDate)
            .ToListAsync();
    }

    public override async Task<IEnumerable<BookLiquidation>> GetAllAsync()
    {
        return await _dbSet
            .Include(l => l.BookDeactivation)
                .ThenInclude(d => d.Book)
            .ToListAsync();
    }
}
