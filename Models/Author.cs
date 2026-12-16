using System.Text.Json.Serialization;

namespace LibraryApi.Models;

public class Author
{
    public int Id { get; set; }

    [JsonPropertyName("first_name")]
    public string FirstName { get; set; } = string.Empty;

    [JsonPropertyName("last_name")]
    public string LastName { get; set; } = string.Empty;

    [JsonIgnore]
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
