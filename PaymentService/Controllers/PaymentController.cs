using Microsoft.AspNetCore.Mvc;
using PaymentService.Data;
using PaymentService.Models;

namespace PaymentService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly PaymentDbContext _context;

    public PaymentsController(PaymentDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> ProcessPayment(int orderId, decimal amount)
    {
        var payment = new Payment
        {
            OrderId = orderId,
            Amount = amount,
            Status = "Processing"
        };

        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();

        // Simulate delay
        await Task.Delay(2000);

        // Simulate random success (80%)
        var random = new Random();
        bool success = random.Next(0, 100) < 80;

        payment.Status = success ? "Success" : "Failed";
        await _context.SaveChangesAsync();

        return Ok(new { success });
    }
}