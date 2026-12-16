using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("authors")]
public class AuthorsController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public AuthorsController(LibraryDbContext context)
    {
        _context = context;
    }

    private static AuthorResponseDto ToDto(Author author) => new()
    {
        Id = author.Id,
        FirstName = author.FirstName,
        LastName = author.LastName
    };

    private static bool IsValidName(string? firstName, string? lastName) =>
        !string.IsNullOrWhiteSpace(firstName) && !string.IsNullOrWhiteSpace(lastName);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuthorResponseDto>>> GetAuthors()
    {
        var authors = await _context.Authors
            .OrderBy(a => a.Id)
            .Select(a => ToDto(a))
            .ToListAsync();

        return Ok(authors);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthorResponseDto>> GetAuthor(int id)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author is null)
            return NotFound();

        return Ok(ToDto(author));
    }

    [HttpPost]
    public async Task<ActionResult<AuthorResponseDto>> CreateAuthor([FromBody] CreateAuthorDto dto)
    {
        if (!IsValidName(dto.FirstName, dto.LastName))
            return BadRequest("First name and last name are required.");

        var author = new Author
        {
            FirstName = dto.FirstName!.Trim(),
            LastName = dto.LastName!.Trim()
        };

        _context.Authors.Add(author);
        await _context.SaveChangesAsync();

        return Created($"/authors/{author.Id}", ToDto(author));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAuthor(int id, [FromBody] UpdateAuthorDto dto)
    {
        if (!IsValidName(dto.FirstName, dto.LastName))
            return BadRequest("First name and last name are required.");

        var author = await _context.Authors.FindAsync(id);
        if (author is null)
            return NotFound();

        author.FirstName = dto.FirstName!.Trim();
        author.LastName = dto.LastName!.Trim();

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAuthor(int id)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author is null)
            return NotFound();

        _context.Authors.Remove(author);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
