using Library.Application.DTOs;
using Library.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookDeactivationController : ControllerBase
{
    private readonly IBookDeactivationService _bookDeactivationService;

    public BookDeactivationController(IBookDeactivationService bookDeactivationService)
    {
        _bookDeactivationService = bookDeactivationService;
    }

    [HttpPost]
    public async Task<ActionResult<BookDeactivationDto>> DeactivateBook([FromBody] DeactivateBookDto deactivateBookDto)
    {
        try
        {
            var result = await _bookDeactivationService.DeactivateBookAsync(deactivateBookDto);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error al dar de baja el libro", error = ex.Message });
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDeactivationDto>>> GetAllDeactivations()
    {
        try
        {
            var deactivations = await _bookDeactivationService.GetAllDeactivationsAsync();
            return Ok(deactivations);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error al obtener las bajas", error = ex.Message });
        }
    }

    [HttpGet("book/{bookId}")]
    public async Task<ActionResult<BookDeactivationDto>> GetDeactivationByBookId(int bookId)
    {
        try
        {
            var deactivation = await _bookDeactivationService.GetDeactivationByBookIdAsync(bookId);
            if (deactivation == null)
            {
                return NotFound(new { message = $"No se encontró una baja para el libro con ID {bookId}" });
            }
            return Ok(deactivation);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error al obtener la baja", error = ex.Message });
        }
    }

    [HttpGet("liquidations")]
    public async Task<ActionResult<IEnumerable<BookLiquidationDto>>> GetActiveLiquidations()
    {
        try
        {
            var liquidations = await _bookDeactivationService.GetActiveLiquidationsAsync();
            return Ok(liquidations);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error al obtener las liquidaciones", error = ex.Message });
        }
    }
}
