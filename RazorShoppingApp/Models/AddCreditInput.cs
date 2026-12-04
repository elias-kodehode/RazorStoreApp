using System.ComponentModel.DataAnnotations;

namespace RazorShoppingApp.Models;

public class AddCreditInput
{
    [Required, Range(0, int.MaxValue)]
    public decimal Amount { get; set; }
}
