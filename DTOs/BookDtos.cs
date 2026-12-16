namespace LibraryApi.DTOs;

public class CreateBookDto
{
    public string? Title { get; set; }
    public int? Year { get; set; }
    public int? AuthorId { get; set; }
}

public class UpdateBookDto
{
    public int? Id { get; set; }
    public string? Title { get; set; }
    public int? Year { get; set; }
    public int? AuthorId { get; set; }
}

public class BookResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public AuthorResponseDto Author { get; set; } = null!;
}
