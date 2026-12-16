using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("books")]
public class BooksController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public BooksController(LibraryDbContext context)
    {
        _context = context;
    }

    private static BookResponseDto ToDto(Book book) => new()
    {
        Id = book.Id,
        Title = book.Title,
        Year = book.Year,
        Author = new AuthorResponseDto
        {
            Id = book.Author.Id,
            FirstName = book.Author.FirstName,
            LastName = book.Author.LastName
        }
    };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookResponseDto>>> GetBooks([FromQuery] int? authorId)
    {
        var query = _context.Books
            .Include(b => b.Author)
            .AsQueryable();

        if (authorId.HasValue)
            query = query.Where(b => b.AuthorId == authorId.Value);

        var books = await query
            .OrderBy(b => b.Id)
            .Select(b => ToDto(b))
            .ToListAsync();

        return Ok(books);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookResponseDto>> GetBook(int id)
    {
        var book = await _context.Books
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book is null)
            return NotFound();

        return Ok(ToDto(book));
    }

    [HttpPost]
    public async Task<ActionResult<BookResponseDto>> CreateBook([FromBody] CreateBookDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) || dto.Year is null || dto.Year < 0 || dto.AuthorId is null)
            return BadRequest("Invalid book data.");

        var author = await _context.Authors.FindAsync(dto.AuthorId.Value);
        if (author is null)
            return BadRequest("Author does not exist.");

        var book = new Book
        {
            Title = dto.Title.Trim(),
            Year = dto.Year.Value,
            AuthorId = author.Id,
            Author = author
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        return Created($"/books/{book.Id}", ToDto(book));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateBook(int id, [FromBody] UpdateBookDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) || dto.Year is null || dto.Year < 0 || dto.AuthorId is null)
            return BadRequest("Invalid book data.");

        var book = await _context.Books.FindAsync(id);
        if (book is null)
            return NotFound();

        var authorExists = await _context.Authors.AnyAsync(a => a.Id == dto.AuthorId.Value);
        if (!authorExists)
            return BadRequest("Author does not exist.");

        book.Title = dto.Title.Trim();
        book.Year = dto.Year.Value;
        book.AuthorId = dto.AuthorId.Value;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book is null)
            return NotFound();

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
