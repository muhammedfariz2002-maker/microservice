namespace OrderService.DTOs;

public class CreateOrderRequest
{
    public int UserId { get; set; }
    public decimal Amount { get; set; }
}