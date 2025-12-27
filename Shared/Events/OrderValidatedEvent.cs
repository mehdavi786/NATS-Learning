namespace Shared.Events;

public class OrderValidatedEvent
{
    public string OrderId { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public bool InventoryAvailable { get; set; }
    public DateTime ValidatedAt { get; set; } = DateTime.UtcNow;
}