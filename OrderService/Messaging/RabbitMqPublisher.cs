using Microsoft.EntityFrameworkCore.Metadata;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace OrderService.Messaging;

public class RabbitMqPublisher
{
    private readonly RabbitMQ.Client.IConnection _connection;
    private readonly RabbitMQ.Client.IModel _channel;

    public RabbitMqPublisher()
    {
        var factory = new ConnectionFactory()
        {
            HostName = "localhost"
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        _channel.QueueDeclare(
            queue: "order-confirmed",
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null);
    }

    public void Publish<T>(T message)
    {
        var body = Encoding.UTF8.GetBytes(
            JsonSerializer.Serialize(message));

        _channel.BasicPublish(
            exchange: "",
            routingKey: "order-confirmed",
            basicProperties: null,
            body: body);
    }
}