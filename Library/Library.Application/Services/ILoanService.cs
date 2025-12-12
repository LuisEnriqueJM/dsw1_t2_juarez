using Library.Application.DTOs;

namespace Library.Application.Services;

public interface ILoanService
{
    Task<IEnumerable<LoanDto>> GetAllLoansAsync();
    Task<LoanDto?> GetLoanByIdAsync(int id);
    Task<IEnumerable<LoanDto>> GetActiveLoansByBookIdAsync(int bookId);
    Task<IEnumerable<LoanDto>> GetLoansByBorrowerEmailAsync(string email);
    Task<IEnumerable<LoanDto>> GetOverdueLoansAsync();
    Task<LoanDto> CreateLoanAsync(CreateLoanDto createLoanDto);
    Task<LoanDto> ReturnLoanAsync(int loanId);
    Task<bool> DeleteLoanAsync(int id);
}
