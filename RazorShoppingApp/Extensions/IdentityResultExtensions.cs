using Microsoft.AspNetCore.Identity;

//namespace RazorShoppingApp.Extensions;

public static class IdentityResultExtensions
{
    extension(IdentityResult result)
    {
        public void EnsureSucceeded()
        {
            if (!result.Succeeded)
                throw new InvalidOperationException(
                    string.Join(", ",
                        result.Errors.Select(x => x.Description)));
        }
    }
}
