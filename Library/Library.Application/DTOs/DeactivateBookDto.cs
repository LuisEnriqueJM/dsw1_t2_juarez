namespace Library.Application.DTOs;

public class DeactivateBookDto
{
    public int BookId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string DeactivatedBy { get; set; } = string.Empty;
    public decimal? OriginalPrice { get; set; }
    public decimal? DiscountPercentage { get; set; }
}
