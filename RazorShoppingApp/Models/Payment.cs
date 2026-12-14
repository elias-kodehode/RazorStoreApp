using RazorShoppingApp.Data;

namespace RazorShoppingApp.Models;

public class Payment
{
	public int Id { get; set; }

	public string UserId { get; set; } = string.Empty;
	public ApplicationUser User { get; set; } = default!;

	public int OrderId { get; set; }
	public Order Order { get; set; } = default!;
}
