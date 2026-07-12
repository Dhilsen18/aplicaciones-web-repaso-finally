using System.Text.RegularExpressions;

namespace eb4370u202319440.API.Shared.Infrastructure.Interfaces.ASP.Configuration.Extensions;

/// <summary>
/// String extension methods for ASP.NET route naming.
/// </summary>
public static partial class StringExtensions
{
    /// <summary>
    /// Converts PascalCase strings to kebab-case.
    /// </summary>
    /// <param name="value">The string to convert.</param>
    /// <returns>The kebab-case representation.</returns>
    public static string ToKebabCase(this string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return value;

        return KebabCaseRegex().Replace(value, "$1-$2").ToLowerInvariant();
    }

    [GeneratedRegex("([a-z0-9])([A-Z])")]
    private static partial Regex KebabCaseRegex();
}
