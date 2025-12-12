namespace Library.Domain.Entities;

public class BookDeactivation
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public DateTime DeactivationDate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string DeactivatedBy { get; set; } = string.Empty;
    public int StockAtDeactivation { get; set; }

    public Book Book { get; set; } = null!;
    public BookLiquidation? Liquidation { get; set; }
}
