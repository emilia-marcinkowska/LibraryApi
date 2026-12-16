using System.Text.Json.Serialization;

namespace LibraryApi.Models;

public class BookCopy
{
    public int Id { get; set; }
    public string InventoryNumber { get; set; } = string.Empty;
    public bool IsAvailable { get; set; } = true;

    public int BookId { get; set; }

    [JsonIgnore]
    public Book Book { get; set; } = null!;
}
