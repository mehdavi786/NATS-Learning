namespace Shared.Models;

public class InventoryCheckResponse
{
    public string OrderId { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<string> UnavailableProducts { get; set; } = new();
}