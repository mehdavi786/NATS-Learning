namespace Shared.Models;

public class InventoryCheckRequest
{
    public string OrderId { get; set; } = string.Empty;
    public List<OrderItem> Items { get; set; } = new();
}