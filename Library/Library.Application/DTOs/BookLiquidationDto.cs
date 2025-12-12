namespace Library.Application.DTOs;

public class BookLiquidationDto
{
    public int Id { get; set; }
    public int BookDeactivationId { get; set; }
    public int RemainingStock { get; set; }
    public decimal OriginalPrice { get; set; }
    public decimal DiscountPercentage { get; set; }
    public decimal LiquidationPrice { get; set; }
    public DateTime LiquidationDate { get; set; }
    public string Notes { get; set; } = string.Empty;
}
