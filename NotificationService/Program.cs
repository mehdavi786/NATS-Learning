using System.Text;
using System.Text.Json;
using NATS.Client.Core;
using NATS.Net;
using Shared.Events;

Console.WriteLine("=== Notification Service Starting ===");

// Connect to NATS
var options = new NatsOpts { Url = "nats://localhost:4222" };
await using var nats = new NatsConnection(options);

Console.WriteLine("Connected to NATS server");
Console.WriteLine("Subscribing to: orders.> (all order events)");
Console.WriteLine("\nWaiting for events to send notifications...\n");

// Subscribe to all order events using wildcard
await foreach (var msg in nats.SubscribeAsync<byte[]>("orders.>"))
{
    try
    {
        var data = msg.Data;
        if (data == null) continue;

        var subject = msg.Subject;
        var json = Encoding.UTF8.GetString(data);

        Console.WriteLine($"\n📧 Notification Triggered");
        Console.WriteLine($"   Event: {subject}");

        // Handle different event types
        switch (subject)
        {
            case "orders.created":
                var createdEvent = JsonSerializer.Deserialize<OrderCreatedEvent>(json);
                if (createdEvent != null)
                {
                    Console.WriteLine($"   To: {createdEvent.CustomerEmail}");
                    Console.WriteLine($"   Subject: Order Confirmation - {createdEvent.OrderId}");
                    Console.WriteLine($"   Message: Thank you for your order of ${createdEvent.TotalAmount:F2}");
                    Console.WriteLine($"   ✓ Email sent: Order received");
                }
                break;

            case "orders.validated":
                var validatedEvent = JsonSerializer.Deserialize<OrderValidatedEvent>(json);
                if (validatedEvent != null)
                {
                    Console.WriteLine($"   To: {validatedEvent.CustomerName}");
                    Console.WriteLine($"   Subject: Order Update - {validatedEvent.OrderId}");
                    Console.WriteLine($"   Message: Your order has been validated and is being processed");
                    Console.WriteLine($"   ✓ SMS sent: Inventory confirmed");
                }
                break;

            case "orders.paid":
                var paidEvent = JsonSerializer.Deserialize<OrderPaidEvent>(json);
                if (paidEvent != null)
                {
                    Console.WriteLine($"   To: {paidEvent.CustomerName}");
                    Console.WriteLine($"   Subject: Payment Successful - {paidEvent.OrderId}");
                    Console.WriteLine($"   Message: Payment of ${paidEvent.AmountPaid:F2} received via {paidEvent.PaymentMethod}");
                    Console.WriteLine($"   Transaction: {paidEvent.TransactionId}");
                    Console.WriteLine($"   ✓ Email sent: Payment confirmation");
                    Console.WriteLine($"   ✓ Push notification sent");
                }
                break;

            case "orders.failed":
                var failedEvent = JsonSerializer.Deserialize<OrderFailedEvent>(json);
                if (failedEvent != null)
                {
                    Console.WriteLine($"   Subject: Order Failed - {failedEvent.OrderId}");
                    Console.WriteLine($"   Reason: {failedEvent.Reason}");
                    Console.WriteLine($"   Failed At: {failedEvent.FailedAt}");
                    Console.WriteLine($"   ✓ Email sent: Order failure notification");
                }
                break;

            default:
                Console.WriteLine($"   Unknown event type: {subject}");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"⚠ Error processing notification: {ex.Message}");
    }
}