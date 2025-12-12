using Library.Domain.Entities;
using Library.Domain.Ports.Out;
using Library.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

public class LoanRepository : Repository<Loan>, ILoanRepository
{
    public LoanRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Loan>> GetActiveLoansByBookIdAsync(int bookId)
    {
        return await _dbSet
            .Include(l => l.Book)
            .Where(l => l.BookId == bookId && l.Status == LoanStatus.Active)
            .ToListAsync();
    }

    public async Task<IEnumerable<Loan>> GetLoansByBorrowerEmailAsync(string email)
    {
        return await _dbSet
            .Include(l => l.Book)
            .Where(l => l.BorrowerEmail == email)
            .OrderByDescending(l => l.LoanDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Loan>> GetOverdueLoansAsync()
    {
        var today = DateTime.Today;
        return await _dbSet
            .Include(l => l.Book)
            .Where(l => l.Status == LoanStatus.Active && l.DueDate < today)
            .ToListAsync();
    }

    public async Task<IEnumerable<Loan>> GetLoanHistoryByBookIdAsync(int bookId)
    {
        return await _dbSet
            .Include(l => l.Book)
            .Where(l => l.BookId == bookId)
            .OrderByDescending(l => l.LoanDate)
            .ToListAsync();
    }

    public override async Task<Loan?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(l => l.Book)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public override async Task<IEnumerable<Loan>> GetAllAsync()
    {
        return await _dbSet
            .Include(l => l.Book)
            .ToListAsync();
    }
}
