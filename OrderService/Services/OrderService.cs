using OrderService.DTOs;
using OrderService.Interfaces;
using OrderService.Models;
using OrderService.Messaging;

namespace OrderService.Services;

public class OrderServiceImpl : IOrderService
{
    private readonly IOrderRepository _repository;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly RabbitMqPublisher _publisher;

    public OrderServiceImpl(IOrderRepository repository, IHttpClientFactory httpClientFactory, RabbitMqPublisher publisher)
    {
        _repository = repository;
        _httpClientFactory = httpClientFactory;
        _publisher = publisher;
    }

    public async Task<Order> CreateOrderAsync(int userId, decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.");

        var order = new Order
        {
            UserId = userId,
            Amount = amount,
            Status = "PendingPayment"
        };

        // Save initial order
        order = await _repository.AddAsync(order);

        var client = _httpClientFactory.CreateClient("PaymentClient");

        try
        {
            var response = await client.PostAsync(
                $"api/payments?orderId={order.Id}&amount={order.Amount}",
                null);

            if (!response.IsSuccessStatusCode)
            {
                order.Status = "PaymentFailed";
            }
            else
            {
                var result = await response
                    .Content
                    .ReadFromJsonAsync<PaymentResponse>();

                order.Status = result != null && result.success
                    ? "Confirmed"
                    : "PaymentFailed";
            }
        }
        catch (Exception)
        {
            // If Payment service is down or network fails
            order.Status = "PaymentFailed";
        }

        if (order.Status == "Confirmed")
        {
            var orderEvent = new OrderConfirmedEvent
            {
                OrderId = order.Id,
                UserId = order.UserId,
                Amount = order.Amount
            };

            _publisher.Publish(orderEvent);
        }

        // Update final status
        await _repository.UpdateAsync(order);

        return order;
    }

    public async Task<Order?> GetOrderByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }
}