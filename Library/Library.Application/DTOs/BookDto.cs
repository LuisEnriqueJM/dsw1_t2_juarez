namespace Library.Application.DTOs;

public class BookDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public DateTime PublishedDate { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
