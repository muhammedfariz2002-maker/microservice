using OrderService.Models;

namespace OrderService.Interfaces;

public interface IOrderService
{
    Task<Order> CreateOrderAsync(int userId, decimal amount);
    Task<Order?> GetOrderByIdAsync(int id);
}