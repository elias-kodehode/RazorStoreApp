using RazorShoppingApp.Enums;

namespace RazorShoppingApp.Models;

public class Payment
{
	public int Id { get; set; }

	public int OrderId { get; set; }
	public Order Order { get; set; } = default!;

	public decimal Amount { get; set; }

	public PaymentMethod Method { get; set; }
	public PaymentStatus Status { get; set; }

	public string Currency { get; set; } = "NOK";
	public string Reference { get; set; } = Guid.NewGuid().ToString("N");
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public DateTime? CompletedAt { get; set; }
}
