using System.Text;
using System.Text.Json;
using NATS.Client.Core;
using NATS.Net;
using Shared.Events;
using Shared.Models;

Console.WriteLine("=== Order Service Starting ===");

// Connect to NATS
var options = new NatsOpts { Url = "nats://localhost:4222" };
await using var nats = new NatsConnection(options);

Console.WriteLine("Connected to NATS server");
Console.WriteLine("This service publishes orders to 'orders.created' subject");
Console.WriteLine("\nMenu:");
Console.WriteLine("1. Create sample order");
Console.WriteLine("2. Exit");

while (true)
{
    Console.Write("\nEnter choice: ");
    var choice = Console.ReadLine();

    if (choice == "2")
    {
        Console.WriteLine("Shutting down Order Service...");
        break;
    }

    if (choice == "1")
    {
        var order = CreateSampleOrder();
        await PublishOrderCreated(nats, order);
    }
    else
    {
        Console.WriteLine("Invalid choice. Try again.");
    }
}

static Order CreateSampleOrder()
{
    var random = new Random();
    var customerNames = new[] { "Alice Johnson", "Bob Smith", "Charlie Brown", "Diana Prince" };
    var products = new[]
    {
        ("PROD-001", "Laptop", 999.99m),
        ("PROD-002", "Mouse", 29.99m),
        ("PROD-003", "Keyboard", 79.99m),
        ("PROD-004", "Monitor", 299.99m)
    };

    var order = new Order
    {
        CustomerName = customerNames[random.Next(customerNames.Length)],
        CustomerEmail = $"customer{random.Next(1000)}@example.com",
        Items = new List<OrderItem>()
    };

    // Add 1-3 random items
    var itemCount = random.Next(1, 4);
    for (int i = 0; i < itemCount; i++)
    {
        var product = products[random.Next(products.Length)];
        order.Items.Add(new OrderItem
        {
            ProductId = product.Item1,
            ProductName = product.Item2,
            Quantity = random.Next(1, 5),
            Price = product.Item3
        });
    }

    order.TotalAmount = order.Items.Sum(item => item.Price * item.Quantity);

    return order;
}

static async Task PublishOrderCreated(NatsConnection nats, Order order)
{
    var orderEvent = new OrderCreatedEvent
    {
        OrderId = order.OrderId,
        CustomerName = order.CustomerName,
        CustomerEmail = order.CustomerEmail,
        TotalAmount = order.TotalAmount,
        CreatedAt = order.CreatedAt
    };

    var json = JsonSerializer.Serialize(orderEvent);
    var data = Encoding.UTF8.GetBytes(json);

    await nats.PublishAsync("orders.created", data);

    Console.WriteLine($"\n✓ Order Published to NATS:");
    Console.WriteLine($"  Order ID: {order.OrderId}");
    Console.WriteLine($"  Customer: {order.CustomerName}");
    Console.WriteLine($"  Total: ${order.TotalAmount:F2}");
    Console.WriteLine($"  Items: {order.Items.Count}");
    Console.WriteLine($"  Subject: orders.created");
}