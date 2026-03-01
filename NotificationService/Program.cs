using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

Console.WriteLine("Notification Service Started...");

var factory = new ConnectionFactory()
{
    HostName = "localhost"
};

using var connection = factory.CreateConnection();
using var channel = connection.CreateModel();

channel.QueueDeclare(
    queue: "order-confirmed",
    durable: false,
    exclusive: false,
    autoDelete: false,
    arguments: null);

var consumer = new EventingBasicConsumer(channel);

consumer.Received += (model, ea) =>
{
    var body = ea.Body.ToArray();
    var message = Encoding.UTF8.GetString(body);

    var orderEvent = JsonSerializer.Deserialize<OrderConfirmedEvent>(message);

    Console.WriteLine($"📧 Email sent for Order {orderEvent?.OrderId}, Amount: {orderEvent?.Amount}");

    // Acknowledge message
    channel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);
};

channel.BasicConsume(
    queue: "order-confirmed",
    autoAck: false,
    consumer: consumer);

Console.WriteLine("Waiting for messages...");
Console.ReadLine();

public class OrderConfirmedEvent
{
    public int OrderId { get; set; }
    public int UserId { get; set; }
    public decimal Amount { get; set; }
}