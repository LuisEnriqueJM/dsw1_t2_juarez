using Library.Application.DTOs;

namespace Library.Application.Services;

public interface IBookDeactivationService
{
    Task<BookDeactivationDto> DeactivateBookAsync(DeactivateBookDto deactivateBookDto);
    Task<IEnumerable<BookDeactivationDto>> GetAllDeactivationsAsync();
    Task<BookDeactivationDto?> GetDeactivationByBookIdAsync(int bookId);
    Task<IEnumerable<BookLiquidationDto>> GetActiveLiquidationsAsync();
}
