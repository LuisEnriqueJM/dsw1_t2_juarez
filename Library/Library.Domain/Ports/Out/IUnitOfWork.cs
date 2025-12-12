namespace Library.Domain.Ports.Out;

public interface IUnitOfWork : IDisposable
{
    IBookRepository BookRepository { get; }
    ILoanRepository LoanRepository { get; }
    IBookDeactivationRepository BookDeactivationRepository { get; }
    IBookLiquidationRepository BookLiquidationRepository { get; }
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
