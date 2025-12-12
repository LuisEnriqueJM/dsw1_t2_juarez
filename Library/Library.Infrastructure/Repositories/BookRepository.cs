using Library.Domain.Entities;
using Library.Domain.Ports.Out;
using Library.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

public class BookRepository : Repository<Book>, IBookRepository
{
    public BookRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Book?> GetByISBNAsync(string isbn)
    {
        return await _dbSet.FirstOrDefaultAsync(b => b.ISBN == isbn);
    }

    public async Task<IEnumerable<Book>> GetAvailableBooksAsync()
    {
        return await _dbSet
            .Where(b => b.AvailableCopies > 0 && b.IsActive)
            .ToListAsync();
    }

    public async Task<IEnumerable<Book>> SearchByTitleOrAuthorAsync(string searchTerm)
    {
        return await _dbSet
            .Where(b => (b.Title.Contains(searchTerm) || b.Author.Contains(searchTerm)) && b.IsActive)
            .ToListAsync();
    }

    public override async Task<Book?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(b => b.Loans)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public override async Task<IEnumerable<Book>> GetAllAsync()
    {
        return await _dbSet
            .Where(b => b.IsActive)
            .Include(b => b.Loans)
            .ToListAsync();
    }
}
