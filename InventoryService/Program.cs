using System.Text;
using System.Text.Json;
using NATS.Client.Core;
using NATS.Net;
using Shared.Events;

Console.WriteLine("=== Inventory Service Starting ===");

// Simulated inventory database
var inventory = new Dictionary<string, int>
{
    { "PROD-001", 10 }, // Laptop - 10 in stock
    { "PROD-002", 50 }, // Mouse - 50 in stock
    { "PROD-003", 25 }, // Keyboard - 25 in stock
    { "PROD-004", 5 }   // Monitor - 5 in stock (low stock)
};

// Connect to NATS
var options = new NatsOpts { Url = "nats://localhost:4222" };
await using var nats = new NatsConnection(options);

Console.WriteLine("Connected to NATS server");
Console.WriteLine("Subscribing to: orders.created");
Console.WriteLine("Will publish to: orders.validated OR orders.failed");
Console.WriteLine("\nWaiting for orders...\n");

// Subscribe to orders.created
await foreach (var msg in nats.SubscribeAsync<byte[]>("orders.created"))
{
    try
    {
        // Correctly deserialize from byte array
        var data = msg.Data;
        if (data == null)
        {
            Console.WriteLine("⚠ Received null data");
            continue;
        }

        var json = Encoding.UTF8.GetString(data);
        var orderEvent = JsonSerializer.Deserialize<OrderCreatedEvent>(json);

        if (orderEvent == null)
        {
            Console.WriteLine("⚠ Received invalid order event");
            continue;
        }

        Console.WriteLine($"\n📦 Received Order: {orderEvent.OrderId}");
        Console.WriteLine($"   Customer: {orderEvent.CustomerName}");
        Console.WriteLine($"   Amount: ${orderEvent.TotalAmount:F2}");

        // Simulate inventory check (90% success rate)
        var random = new Random();
        var isAvailable = random.Next(100) < 90;

        if (isAvailable)
        {
            // Publish success event
            var validatedEvent = new OrderValidatedEvent
            {
                OrderId = orderEvent.OrderId,
                CustomerName = orderEvent.CustomerName,
                TotalAmount = orderEvent.TotalAmount,
                InventoryAvailable = true
            };

            var validatedJson = JsonSerializer.Serialize(validatedEvent);
            var eventData = Encoding.UTF8.GetBytes(validatedJson);

            await nats.PublishAsync("orders.validated", eventData);

            Console.WriteLine($"   ✓ Inventory Check: PASSED");
            Console.WriteLine($"   ✓ Published to: orders.validated");
        }
        else
        {
            // Publish failure event
            var failedEvent = new OrderFailedEvent
            {
                OrderId = orderEvent.OrderId,
                Reason = "Insufficient inventory",
                FailedAt = "InventoryService"
            };

            var failedJson = JsonSerializer.Serialize(failedEvent);
            var eventData = Encoding.UTF8.GetBytes(failedJson);

            await nats.PublishAsync("orders.failed", eventData);

            Console.WriteLine($"   ✗ Inventory Check: FAILED");
            Console.WriteLine($"   ✗ Published to: orders.failed");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"⚠ Error processing message: {ex.Message}");
    }
}