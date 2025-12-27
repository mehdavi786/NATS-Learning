using System.Text;
using Microsoft.AspNetCore.SignalR;
using NATS.Client.Core;
using NATS.Net;
using WebSocketGateway.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Add SignalR
builder.Services.AddSignalR();

// Add CORS for Next.js frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowNextJs", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// Add NATS connection as singleton
builder.Services.AddSingleton<NatsConnection>(sp =>
{
    var options = new NatsOpts { Url = "nats://localhost:4222" };
    var connection = new NatsConnection(options);
    return connection;
});

var app = builder.Build();

app.UseCors("AllowNextJs");

app.MapHub<EventHub>("/eventhub");

app.MapGet("/", () => "WebSocket Gateway is running. Connect via SignalR at /eventhub");

// Background service to forward NATS events to SignalR
var nats = app.Services.GetRequiredService<NatsConnection>();
var hubContext = app.Services.GetRequiredService<IHubContext<EventHub>>();

_ = Task.Run(async () =>
{
    Console.WriteLine("WebSocket Gateway: Subscribing to all order events (orders.>)");
    
    await foreach (var msg in nats.SubscribeAsync<byte[]>("orders.>"))
    {
        try
        {
            var subject = msg.Subject;
            var data = msg.Data;
            
            if (data != null)
            {
                var json = Encoding.UTF8.GetString(data);
                
                Console.WriteLine($"Forwarding event: {subject}");
                
                // Send to all connected SignalR clients
                await hubContext.Clients.All.SendAsync("ReceiveEvent", subject, json);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error forwarding event: {ex.Message}");
        }
    }
});

app.Run("http://localhost:5000");