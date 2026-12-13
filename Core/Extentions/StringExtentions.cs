using System.Security.Cryptography;
using System.Text;

namespace Core.Extentions;

public static class StringExtentions
{
    // Constant-time so response timing can't be used to guess the secret one character at a time.
    public static bool MatchesSecret(this string? actual, string? expected)
    {
        if (string.IsNullOrEmpty(expected) || actual is null)
        {
            return false;
        }

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(actual),
            Encoding.UTF8.GetBytes(expected)
        );
    }
}
