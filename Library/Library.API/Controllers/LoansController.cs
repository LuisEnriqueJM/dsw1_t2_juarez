using Library.Application.DTOs;
using Library.Application.Services;
using Library.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    private readonly ILoanService _loanService;

    public LoansController(ILoanService loanService)
    {
        _loanService = loanService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetAllLoans()
    {
        try
        {
            var loans = await _loanService.GetAllLoansAsync();
            return Ok(loans);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error al obtener los préstamos", error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LoanDto>> GetLoanById(int id)
    {
        try
        {
            var loan = await _loanService.GetLoanByIdAsync(id);
            if (loan == null)
            {
                return NotFound(new { message = $"Préstamo con ID {id} no encontrado" });
            }
            return Ok(loan);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error al obtener el préstamo", error = ex.Message });
        }
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetActiveLoans()
    {
        try
        {
            var loans = await _loanService.GetAllLoansAsync();
            var activeLoans = loans.Where(l => l.Status != LoanStatus.Returned);
            return Ok(activeLoans);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error al obtener préstamos activos", error = ex.Message });
        }
    }

    [HttpGet("book/{bookId}")]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetActiveLoansByBookId(int bookId)
    {
        try
        {
            var loans = await _loanService.GetActiveLoansByBookIdAsync(bookId);
            return Ok(loans);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error al obtener préstamos del libro", error = ex.Message });
        }
    }

    [HttpGet("borrower/{email}")]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetLoansByBorrowerEmail(string email)
    {
        try
        {
            var loans = await _loanService.GetLoansByBorrowerEmailAsync(email);
            return Ok(loans);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error al obtener préstamos del usuario", error = ex.Message });
        }
    }

    [HttpGet("overdue")]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetOverdueLoans()
    {
        try
        {
            var loans = await _loanService.GetOverdueLoansAsync();
            return Ok(loans);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error al obtener préstamos vencidos", error = ex.Message });
        }
    }

    [HttpPost]
    public async Task<ActionResult<LoanDto>> CreateLoan([FromBody] CreateLoanDto createLoanDto)
    {
        try
        {
            var loan = await _loanService.CreateLoanAsync(createLoanDto);
            return CreatedAtAction(nameof(GetLoanById), new { id = loan.Id }, loan);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error al crear el préstamo", error = ex.Message });
        }
    }

    [HttpPut("{id}/return")]
    public async Task<ActionResult<LoanDto>> ReturnLoan(int id)
    {
        try
        {
            var loan = await _loanService.ReturnLoanAsync(id);
            return Ok(loan);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error al procesar la devolución", error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteLoan(int id)
    {
        try
        {
            var result = await _loanService.DeleteLoanAsync(id);
            if (!result)
            {
                return NotFound(new { message = $"Préstamo con ID {id} no encontrado" });
            }
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error al eliminar el préstamo", error = ex.Message });
        }
    }
}
