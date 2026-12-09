#nullable enable

using System;
using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace ImoveisCrawler.Helpers;

public static class ImovelParsing
{
    private static readonly Regex NonAlphanumeric = new("[^a-zA-Z0-9]", RegexOptions.Compiled);
    private static readonly Regex NonDigitOrComma = new("[^0-9,]", RegexOptions.Compiled);
    private static readonly Regex LeadingFloat = new(@"^\d+(\.\d+)?", RegexOptions.Compiled);
    private static readonly Regex Tags = new("<[^>]*>", RegexOptions.Compiled);
    private static readonly Regex Spaces = new(@"\s+", RegexOptions.Compiled);

    /// <summary>
    /// Port of convertImovelType: lowercases, strips everything that is not [a-zA-Z0-9],
    /// then returns "Casa", "Apartamento" or "Desconhecido".
    /// </summary>
    public static string ConvertImovelType(string? imovelType)
    {
        var formatted = NonAlphanumeric.Replace((imovelType ?? string.Empty).ToLowerInvariant(), "");

        if (formatted.Contains("casa")) return ImovelTypes.Casa;
        if (formatted.Contains("apartamento")) return ImovelTypes.Apartamento;
        return ImovelTypes.Desconhecido;
    }

    /// <summary>
    /// Port of convertToNumber: keeps only digits and commas, turns the FIRST comma into a dot
    /// and parses the leading number (like parseFloat). Returns null where JS would return NaN.
    /// "R$ 76.700,00" => 76700
    /// </summary>
    public static decimal? ConvertToNumber(string? value)
    {
        if (string.IsNullOrEmpty(value)) return null;

        var cleaned = NonDigitOrComma.Replace(value, "");

        // JS String.replace with a string pattern only replaces the first occurrence.
        var commaIndex = cleaned.IndexOf(',');
        if (commaIndex >= 0)
            cleaned = cleaned.Remove(commaIndex, 1).Insert(commaIndex, ".");

        // parseFloat reads the longest valid numeric prefix and ignores the rest.
        var match = LeadingFloat.Match(cleaned);
        if (!match.Success) return null;

        return decimal.Parse(match.Value, NumberStyles.Number, CultureInfo.InvariantCulture);
    }

    public static string StripHtmlTags(string? html)
    {
        if (string.IsNullOrEmpty(html)) return string.Empty;
        var noTags = Tags.Replace(html, " ");
        return Spaces.Replace(WebUtility.HtmlDecode(noTags), " ").Trim();
    }

    /// <summary>Deterministic slug (SHA-256 hex of title+description+amount). Replace with your real encrypt().</summary>
    public static string CreateSlug(string title, string description, decimal amount)
    {
        var input = $"{title}{description}{amount.ToString(CultureInfo.InvariantCulture)}";
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(input))).ToLowerInvariant();
    }
}