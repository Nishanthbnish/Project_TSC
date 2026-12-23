using System.Security.Cryptography;

namespace AgriTrade.Api.Identity;

public static class InvitationTokenSecurity
{
    public static bool Verify(string? suppliedToken, string? storedHash)
    {
        if (string.IsNullOrWhiteSpace(suppliedToken) || string.IsNullOrWhiteSpace(storedHash))
        {
            return false;
        }

        try
        {
            var suppliedBytes = Convert.FromHexString(suppliedToken.Trim());
            var suppliedHash = SHA256.HashData(suppliedBytes);
            var storedBytes = Convert.FromHexString(storedHash.Trim());

            return suppliedHash.Length == storedBytes.Length
                && CryptographicOperations.FixedTimeEquals(suppliedHash, storedBytes);
        }
        catch (FormatException)
        {
            return false;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }
}
