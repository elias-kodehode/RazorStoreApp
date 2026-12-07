using System.Globalization;

namespace RazorShoppingApp.Extensions;

public static class CurrencyExtensions
{
    private static readonly CultureInfo Norwegian = CultureInfo.GetCultureInfo("nb-NO");
    extension(decimal amount)
    {
        public string ToNok()
        {
            return $"{amount.ToString("N2", Norwegian)} kr";
        }
    }
}
