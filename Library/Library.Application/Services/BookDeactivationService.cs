using AutoMapper;
using Library.Application.DTOs;
using Library.Domain.Entities;
using Library.Domain.Ports.Out;

namespace Library.Application.Services;

public class BookDeactivationService : IBookDeactivationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public BookDeactivationService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<BookDeactivationDto> DeactivateBookAsync(DeactivateBookDto deactivateBookDto)
    {
        try
        {
            // Iniciar transacción
            await _unitOfWork.BeginTransactionAsync();

            // 1. Verificar que el libro existe y está activo
            var book = await _unitOfWork.BookRepository.GetByIdAsync(deactivateBookDto.BookId);
            if (book == null)
            {
                throw new KeyNotFoundException($"Libro con ID {deactivateBookDto.BookId} no encontrado.");
            }

            if (!book.IsActive)
            {
                throw new InvalidOperationException("El libro ya está dado de baja.");
            }

            // 2. Verificar si tiene préstamos activos
            var activeLoans = await _unitOfWork.LoanRepository.GetActiveLoansByBookIdAsync(deactivateBookDto.BookId);
            if (activeLoans.Any())
            {
                throw new InvalidOperationException("No se puede dar de baja un libro con préstamos activos.");
            }

            // 3. Crear registro de baja
            var deactivation = new BookDeactivation
            {
                BookId = deactivateBookDto.BookId,
                DeactivationDate = DateTime.Now,
                Reason = deactivateBookDto.Reason,
                DeactivatedBy = deactivateBookDto.DeactivatedBy,
                StockAtDeactivation = book.AvailableCopies
            };

            await _unitOfWork.BookDeactivationRepository.AddAsync(deactivation);

            // 4. Si tiene stock mayor a 0, crear registro de liquidación
            BookLiquidation? liquidation = null;
            if (book.AvailableCopies > 0)
            {
                if (!deactivateBookDto.OriginalPrice.HasValue || !deactivateBookDto.DiscountPercentage.HasValue)
                {
                    throw new ArgumentException("Debe especificar precio original y porcentaje de descuento para libros con stock.");
                }

                var discountAmount = deactivateBookDto.OriginalPrice.Value * (deactivateBookDto.DiscountPercentage.Value / 100);
                var liquidationPrice = deactivateBookDto.OriginalPrice.Value - discountAmount;

                liquidation = new BookLiquidation
                {
                    BookDeactivationId = deactivation.Id,
                    RemainingStock = book.AvailableCopies,
                    OriginalPrice = deactivateBookDto.OriginalPrice.Value,
                    DiscountPercentage = deactivateBookDto.DiscountPercentage.Value,
                    LiquidationPrice = liquidationPrice,
                    LiquidationDate = DateTime.Now,
                    Notes = $"Liquidación automática - Stock disponible: {book.AvailableCopies}"
                };

                await _unitOfWork.BookLiquidationRepository.AddAsync(liquidation);
            }

            // 5. Marcar el libro como inactivo
            book.IsActive = false;
            await _unitOfWork.BookRepository.UpdateAsync(book);

            // 6. Confirmar transacción
            await _unitOfWork.CommitTransactionAsync();

            // 7. Preparar respuesta
            var result = _mapper.Map<BookDeactivationDto>(deactivation);
            result.BookTitle = book.Title;
            result.BookISBN = book.ISBN;

            if (liquidation != null)
            {
                result.Liquidation = _mapper.Map<BookLiquidationDto>(liquidation);
            }

            return result;
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<IEnumerable<BookDeactivationDto>> GetAllDeactivationsAsync()
    {
        var deactivations = await _unitOfWork.BookDeactivationRepository.GetAllWithDetailsAsync();
        return _mapper.Map<IEnumerable<BookDeactivationDto>>(deactivations);
    }

    public async Task<BookDeactivationDto?> GetDeactivationByBookIdAsync(int bookId)
    {
        var deactivation = await _unitOfWork.BookDeactivationRepository.GetByBookIdAsync(bookId);
        return deactivation == null ? null : _mapper.Map<BookDeactivationDto>(deactivation);
    }

    public async Task<IEnumerable<BookLiquidationDto>> GetActiveLiquidationsAsync()
    {
        var liquidations = await _unitOfWork.BookLiquidationRepository.GetAllActiveAsync();
        return _mapper.Map<IEnumerable<BookLiquidationDto>>(liquidations);
    }
}
