using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("copies")]
public class CopiesController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public CopiesController(LibraryDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookCopy>>> GetCopies([FromQuery] int? bookId)
    {
        var query = _context.Copies.AsQueryable();
        if (bookId.HasValue)
            query = query.Where(c => c.BookId == bookId.Value);

        return Ok(await query.OrderBy(c => c.Id).ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookCopy>> GetCopy(int id)
    {
        var copy = await _context.Copies.FindAsync(id);
        return copy is null ? NotFound() : Ok(copy);
    }

    [HttpPost]
    public async Task<ActionResult<BookCopy>> CreateCopy([FromBody] CreateCopyDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.InventoryNumber))
            return BadRequest("Inventory number is required.");

        var bookExists = await _context.Books.AnyAsync(b => b.Id == dto.BookId);
        if (!bookExists)
            return BadRequest("Book does not exist.");

        var copy = new BookCopy
        {
            InventoryNumber = dto.InventoryNumber.Trim(),
            IsAvailable = dto.IsAvailable,
            BookId = dto.BookId
        };

        _context.Copies.Add(copy);
        await _context.SaveChangesAsync();

        return Created($"/copies/{copy.Id}", copy);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCopy(int id, [FromBody] UpdateCopyDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.InventoryNumber))
            return BadRequest("Inventory number is required.");

        var copy = await _context.Copies.FindAsync(id);
        if (copy is null)
            return NotFound();

        var bookExists = await _context.Books.AnyAsync(b => b.Id == dto.BookId);
        if (!bookExists)
            return BadRequest("Book does not exist.");

        copy.InventoryNumber = dto.InventoryNumber.Trim();
        copy.IsAvailable = dto.IsAvailable;
        copy.BookId = dto.BookId;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCopy(int id)
    {
        var copy = await _context.Copies.FindAsync(id);
        if (copy is null)
            return NotFound();

        _context.Copies.Remove(copy);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
