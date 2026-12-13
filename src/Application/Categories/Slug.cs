using System.Text;

namespace StayHere.Application.Categories;

public static class Slug
{
    /// <summary>"Bars and lounges" → "bars-and-lounges", "50 × 100 plots" → "50-x-100-plots", "4+ bedroom" → "4-plus-bedroom".</summary>
    public static string From(string name)
    {
        var s = name.Trim().ToLowerInvariant()
            .Replace("&", " and ")
            .Replace("+", " plus ")
            .Replace("×", " x ")
            .Replace("'", "");

        var sb = new StringBuilder();
        var lastDash = true;
        foreach (var ch in s)
        {
            if (char.IsAsciiLetterOrDigit(ch))
            {
                sb.Append(ch);
                lastDash = false;
            }
            else if (!lastDash)
            {
                sb.Append('-');
                lastDash = true;
            }
        }
        return sb.ToString().TrimEnd('-');
    }
}
