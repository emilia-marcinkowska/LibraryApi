using System.Text.Json.Serialization;

namespace LibraryApi.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }

    [JsonIgnore]
    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;

    [JsonIgnore]
    public ICollection<BookCopy> Copies { get; set; } = new List<BookCopy>();
}