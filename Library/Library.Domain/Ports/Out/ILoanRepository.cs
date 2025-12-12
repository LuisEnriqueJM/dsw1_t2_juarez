using Library.Domain.Entities;

namespace Library.Domain.Ports.Out;

public interface ILoanRepository : IRepository<Loan>
{
    Task<IEnumerable<Loan>> GetActiveLoansByBookIdAsync(int bookId);
    Task<IEnumerable<Loan>> GetLoansByBorrowerEmailAsync(string email);
    Task<IEnumerable<Loan>> GetOverdueLoansAsync();
    Task<IEnumerable<Loan>> GetLoanHistoryByBookIdAsync(int bookId);
}
