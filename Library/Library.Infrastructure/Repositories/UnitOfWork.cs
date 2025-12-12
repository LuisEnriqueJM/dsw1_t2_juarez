using Library.Domain.Ports.Out;
using Library.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace Library.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    public IBookRepository BookRepository { get; }
    public ILoanRepository LoanRepository { get; }
    public IBookDeactivationRepository BookDeactivationRepository { get; }
    public IBookLiquidationRepository BookLiquidationRepository { get; }

    public UnitOfWork(
        ApplicationDbContext context,
        IBookRepository bookRepository,
        ILoanRepository loanRepository,
        IBookDeactivationRepository bookDeactivationRepository,
        IBookLiquidationRepository bookLiquidationRepository)
    {
        _context = context;
        BookRepository = bookRepository;
        LoanRepository = loanRepository;
        BookDeactivationRepository = bookDeactivationRepository;
        BookLiquidationRepository = bookLiquidationRepository;
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
            }
        }
        catch
        {
            await RollbackTransactionAsync();
            throw;
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
