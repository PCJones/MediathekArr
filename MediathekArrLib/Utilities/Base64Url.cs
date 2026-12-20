using System.Text;

namespace MediathekArrLib.Utilities;

public static class Base64Url
{
    public static string Encode(string value)
    {
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(value))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    public static string Decode(string value)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        // Accept base64url and legacy standard base64. Query parsing turns a
        // literal '+' into a space, so map spaces back to '+' as well.
        var normalized = value
            .Replace(' ', '+')
            .Replace('-', '+')
            .Replace('_', '/');

        normalized = (normalized.Length % 4) switch
        {
            2 => normalized + "==",
            3 => normalized + "=",
            _ => normalized
        };

        return Encoding.UTF8.GetString(Convert.FromBase64String(normalized));
    }
}
