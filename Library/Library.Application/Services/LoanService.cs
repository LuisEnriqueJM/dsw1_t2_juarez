using AutoMapper;
using Library.Application.DTOs;
using Library.Domain.Entities;
using Library.Domain.Ports.Out;

namespace Library.Application.Services;

public class LoanService : ILoanService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public LoanService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<LoanDto>> GetAllLoansAsync()
    {
        var loans = await _unitOfWork.LoanRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<LoanDto>>(loans);
    }

    public async Task<LoanDto?> GetLoanByIdAsync(int id)
    {
        var loan = await _unitOfWork.LoanRepository.GetByIdAsync(id);
        return loan == null ? null : _mapper.Map<LoanDto>(loan);
    }

    public async Task<IEnumerable<LoanDto>> GetActiveLoansByBookIdAsync(int bookId)
    {
        var loans = await _unitOfWork.LoanRepository.GetActiveLoansByBookIdAsync(bookId);
        return _mapper.Map<IEnumerable<LoanDto>>(loans);
    }

    public async Task<IEnumerable<LoanDto>> GetLoansByBorrowerEmailAsync(string email)
    {
        var loans = await _unitOfWork.LoanRepository.GetLoansByBorrowerEmailAsync(email);
        return _mapper.Map<IEnumerable<LoanDto>>(loans);
    }

    public async Task<IEnumerable<LoanDto>> GetOverdueLoansAsync()
    {
        var loans = await _unitOfWork.LoanRepository.GetOverdueLoansAsync();
        return _mapper.Map<IEnumerable<LoanDto>>(loans);
    }

    public async Task<LoanDto> CreateLoanAsync(CreateLoanDto createLoanDto)
    {
        // Verificar que el libro existe
        var book = await _unitOfWork.BookRepository.GetByIdAsync(createLoanDto.BookId);
        if (book == null)
        {
            throw new KeyNotFoundException($"Libro con ID {createLoanDto.BookId} no encontrado.");
        }

        // Verificar que hay copias disponibles
        if (book.AvailableCopies <= 0)
        {
            throw new InvalidOperationException("No hay copias disponibles de este libro.");
        }

        // Crear el pr\u00e9stamo
        var loan = new Loan
        {
            BookId = createLoanDto.BookId,
            BorrowerName = createLoanDto.BorrowerName,
            BorrowerEmail = createLoanDto.BorrowerEmail,
            BorrowerPhone = createLoanDto.BorrowerPhone,
            LoanDate = createLoanDto.LoanDate,
            DueDate = createLoanDto.LoanDate.AddDays(createLoanDto.LoanDurationDays),
            Status = LoanStatus.Active
        };

        // Reducir copias disponibles
        book.AvailableCopies--;

        var createdLoan = await _unitOfWork.LoanRepository.AddAsync(loan);
        await _unitOfWork.BookRepository.UpdateAsync(book);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<LoanDto>(createdLoan);
    }

    public async Task<LoanDto> ReturnLoanAsync(int loanId)
    {
        var loan = await _unitOfWork.LoanRepository.GetByIdAsync(loanId);
        if (loan == null)
        {
            throw new KeyNotFoundException($"Pr\u00e9stamo con ID {loanId} no encontrado.");
        }

        if (loan.Status == LoanStatus.Returned)
        {
            throw new InvalidOperationException("Este pr\u00e9stamo ya ha sido devuelto.");
        }

        // Actualizar el pr\u00e9stamo
        loan.ReturnDate = DateTime.Now;
        loan.Status = LoanStatus.Returned;

        // Incrementar copias disponibles
        var book = await _unitOfWork.BookRepository.GetByIdAsync(loan.BookId);
        if (book != null)
        {
            book.AvailableCopies++;
            await _unitOfWork.BookRepository.UpdateAsync(book);
        }

        await _unitOfWork.LoanRepository.UpdateAsync(loan);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<LoanDto>(loan);
    }

    public async Task<bool> DeleteLoanAsync(int id)
    {
        var loan = await _unitOfWork.LoanRepository.GetByIdAsync(id);
        if (loan == null)
        {
            throw new KeyNotFoundException($"Pr\u00e9stamo con ID {id} no encontrado.");
        }

        // Si el pr\u00e9stamo est\u00e1 activo, incrementar copias disponibles
        if (loan.Status == LoanStatus.Active)
        {
            var book = await _unitOfWork.BookRepository.GetByIdAsync(loan.BookId);
            if (book != null)
            {
                book.AvailableCopies++;
                await _unitOfWork.BookRepository.UpdateAsync(book);
            }
        }

        await _unitOfWork.LoanRepository.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
}
