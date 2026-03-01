namespace OrderService.DTOs;

public class OrderConfirmedEvent
{
    public int OrderId { get; set; }
    public int UserId { get; set; }
    public decimal Amount { get; set; }
}