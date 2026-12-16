namespace LibraryApi.DTOs;

public class CreateCopyDto
{
    public string? InventoryNumber { get; set; }
    public bool IsAvailable { get; set; } = true;
    public int BookId { get; set; }
}

public class UpdateCopyDto
{
    public string? InventoryNumber { get; set; }
    public bool IsAvailable { get; set; }
    public int BookId { get; set; }
}
