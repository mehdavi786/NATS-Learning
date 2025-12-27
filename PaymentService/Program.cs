using System.Text;
using System.Text.Json;
using NATS.Client.Core;
using NATS.Net;
using Shared.Events;

Console.WriteLine("=== Payment Service Starting ===");

// Connect to NATS
var options = new NatsOpts { Url = "nats://localhost:4222" };
await using var nats = new NatsConnection(options);

Console.WriteLine("Connected to NATS server");
Console.WriteLine("Subscribing to: orders.validated");
Console.WriteLine("Will publish to: orders.paid OR orders.failed");
Console.WriteLine("\nWaiting for validated orders...\n");

// Subscribe to orders.validated using queue group for load balancing
await foreach (var msg in nats.SubscribeAsync<byte[]>("orders.validated", queueGroup: "payment-workers"))
{
    try
    {
        var data = msg.Data;
        if (data == null)
        {
            Console.WriteLine("⚠ Received null data");
            continue;
        }

        var json = Encoding.UTF8.GetString(data);
        var validatedEvent = JsonSerializer.Deserialize<OrderValidatedEvent>(json);

        if (validatedEvent == null)
        {
            Console.WriteLine("⚠ Received invalid validated event");
            continue;
        }

        Console.WriteLine($"\n💳 Processing Payment for Order: {validatedEvent.OrderId}");
        Console.WriteLine($"   Customer: {validatedEvent.CustomerName}");
        Console.WriteLine($"   Amount: ${validatedEvent.TotalAmount:F2}");

        // Simulate payment processing delay
        await Task.Delay(1000);

        // Simulate payment success (95% success rate)
        var random = new Random();
        var paymentSuccessful = random.Next(100) < 95;

        if (paymentSuccessful)
        {
            var paymentMethods = new[] { "Credit Card", "Debit Card", "PayPal", "Stripe" };
            
            // Publish payment success event
            var paidEvent = new OrderPaidEvent
            {
                OrderId = validatedEvent.OrderId,
                CustomerName = validatedEvent.CustomerName,
                AmountPaid = validatedEvent.TotalAmount,
                PaymentMethod = paymentMethods[random.Next(paymentMethods.Length)],
                TransactionId = $"TXN-{Guid.NewGuid().ToString()[..8].ToUpper()}"
            };

            var paidJson = JsonSerializer.Serialize(paidEvent);
            var eventData = Encoding.UTF8.GetBytes(paidJson);

            await nats.PublishAsync("orders.paid", eventData);

            Console.WriteLine($"   ✓ Payment Processed Successfully");
            Console.WriteLine($"   ✓ Transaction ID: {paidEvent.TransactionId}");
            Console.WriteLine($"   ✓ Method: {paidEvent.PaymentMethod}");
            Console.WriteLine($"   ✓ Published to: orders.paid");
        }
        else
        {
            // Publish payment failure event
            var failedEvent = new OrderFailedEvent
            {
                OrderId = validatedEvent.OrderId,
                Reason = "Payment declined by payment gateway",
                FailedAt = "PaymentService"
            };

            var failedJson = JsonSerializer.Serialize(failedEvent);
            var eventData = Encoding.UTF8.GetBytes(failedJson);

            await nats.PublishAsync("orders.failed", eventData);

            Console.WriteLine($"   ✗ Payment FAILED");
            Console.WriteLine($"   ✗ Reason: Payment declined");
            Console.WriteLine($"   ✗ Published to: orders.failed");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"⚠ Error processing message: {ex.Message}");
    }
}