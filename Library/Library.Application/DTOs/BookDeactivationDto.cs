namespace Library.Application.DTOs;

public class BookDeactivationDto
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string BookISBN { get; set; } = string.Empty;
    public DateTime DeactivationDate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string DeactivatedBy { get; set; } = string.Empty;
    public int StockAtDeactivation { get; set; }
    public BookLiquidationDto? Liquidation { get; set; }
}
