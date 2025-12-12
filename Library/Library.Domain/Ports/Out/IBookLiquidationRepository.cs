using Library.Domain.Entities;

namespace Library.Domain.Ports.Out;

public interface IBookLiquidationRepository : IRepository<BookLiquidation>
{
    Task<BookLiquidation?> GetByDeactivationIdAsync(int deactivationId);
    Task<IEnumerable<BookLiquidation>> GetAllActiveAsync();
}
