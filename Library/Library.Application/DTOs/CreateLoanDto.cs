namespace Library.Application.DTOs;

public class CreateLoanDto
{
    public int BookId { get; set; }
    public string BorrowerName { get; set; } = string.Empty;
    public string BorrowerEmail { get; set; } = string.Empty;
    public string BorrowerPhone { get; set; } = string.Empty;
    public DateTime LoanDate { get; set; }
    public int LoanDurationDays { get; set; } = 14;
}
