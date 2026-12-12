using System.Globalization;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SmallBusinessOrganizer.Web.Infrastructure;

/// <summary>Formatting helpers and the inline SVG icon set used by the views.</summary>
public static class Ui
{
    private static readonly CultureInfo Bg = CultureInfo.GetCultureInfo("bg-BG");

    public static string Money(decimal value) => value.ToString("N2", Bg) + " €";
    public static string Number(int value) => value.ToString("N0", Bg);
    public static string Number(decimal value) => value.ToString("0.##", Bg);
    public static string Date(DateTime utc) => utc.ToLocalTime().ToString("dd.MM.yyyy", Bg);
    public static string DateTime(DateTime utc) => utc.ToLocalTime().ToString("dd.MM.yyyy HH:mm", Bg);
    public static string Date(DateTime? utc) => utc.HasValue ? Date(utc.Value) : "—";

    /// <summary>"преди 5 мин." style relative time.</summary>
    public static string Ago(DateTime utc)
    {
        var span = System.DateTime.UtcNow - utc;
        if (span.TotalMinutes < 1) return "току-що";
        if (span.TotalMinutes < 60) return $"преди {(int)span.TotalMinutes} мин.";
        if (span.TotalHours < 24) return $"преди {(int)span.TotalHours} ч.";
        if (span.TotalDays < 2) return "вчера";
        if (span.TotalDays < 30) return $"преди {(int)span.TotalDays} дни";
        return Date(utc);
    }

    public static string Initials(string? name)
    {
        var parts = (name ?? "?").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return string.Concat(parts.Take(2).Select(p => char.ToUpperInvariant(p[0])));
    }

    /// <summary>First two letters of a code, used in the small coloured product squares.</summary>
    public static string Short(string? code) => string.IsNullOrEmpty(code) ? "?" : code.Length <= 2 ? code.ToUpperInvariant() : code[..2].ToUpperInvariant();

    public static IHtmlContent Badge(string text, string tone, bool dot = true)
        => new HtmlString($"<span class=\"badge-s badge-s--{tone}\">{(dot ? "<i></i>" : "")}{System.Net.WebUtility.HtmlEncode(text)}</span>");

    public static string MoneyPlain(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    public static IHtmlContent Icon(this IHtmlHelper _, string name, string css = "") => Icon(name, css);

    public static IHtmlContent Icon(string name, string css = "")
    {
        var body = Icons.TryGetValue(name, out var svg) ? svg : Icons["box"];
        return new HtmlString(
            $"<svg class=\"icon {css}\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"1.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\" aria-hidden=\"true\">{body}</svg>");
    }

    private static readonly Dictionary<string, string> Icons = new()
    {
        ["dashboard"] = "<rect x=\"3\" y=\"3\" width=\"7\" height=\"9\" rx=\"1.5\"/><rect x=\"14\" y=\"3\" width=\"7\" height=\"5\" rx=\"1.5\"/><rect x=\"14\" y=\"12\" width=\"7\" height=\"9\" rx=\"1.5\"/><rect x=\"3\" y=\"16\" width=\"7\" height=\"5\" rx=\"1.5\"/>",
        ["box"] = "<path d=\"M21 8l-9-5-9 5 9 5 9-5z\"/><path d=\"M3 8v8l9 5 9-5V8\"/><path d=\"M12 13v8\"/><path d=\"M7.5 5.5l9 5\"/>",
        ["layers"] = "<path d=\"M12 3l9 5-9 5-9-5 9-5z\"/><path d=\"M3 13l9 5 9-5\"/><path d=\"M3 17.5l9 5 9-5\"/>",
        ["tag"] = "<path d=\"M20.6 13.4l-7.2 7.2a2 2 0 0 1-2.8 0L3 13V3h10l7.6 7.6a2 2 0 0 1 0 2.8z\"/><circle cx=\"7.5\" cy=\"7.5\" r=\"1.5\"/>",
        ["warehouse"] = "<path d=\"M3 21V9l9-6 9 6v12\"/><path d=\"M7 21v-8h10v8\"/><path d=\"M7 17h10\"/>",
        ["pin"] = "<path d=\"M12 21s-7-6.2-7-11a7 7 0 0 1 14 0c0 4.8-7 11-7 11z\"/><circle cx=\"12\" cy=\"10\" r=\"2.5\"/>",
        ["swap"] = "<path d=\"M7 7h13l-3-3\"/><path d=\"M17 17H4l3 3\"/>",
        ["clipboard"] = "<rect x=\"5\" y=\"4\" width=\"14\" height=\"17\" rx=\"2\"/><path d=\"M9 4V3h6v1\"/><path d=\"M9 13l2 2 4-4\"/>",
        ["cart"] = "<circle cx=\"9\" cy=\"20\" r=\"1.5\"/><circle cx=\"18\" cy=\"20\" r=\"1.5\"/><path d=\"M2 3h3l2.6 12.4a2 2 0 0 0 2 1.6h8a2 2 0 0 0 2-1.6L21 8H6.2\"/>",
        ["truck"] = "<path d=\"M3 6h11v10H3z\"/><path d=\"M14 9h4l3 3v4h-7\"/><circle cx=\"7\" cy=\"18\" r=\"2\"/><circle cx=\"17\" cy=\"18\" r=\"2\"/>",
        ["users"] = "<circle cx=\"9\" cy=\"8\" r=\"3.5\"/><path d=\"M2.5 20a6.5 6.5 0 0 1 13 0\"/><path d=\"M16 4.5a3.5 3.5 0 0 1 0 7\"/><path d=\"M18 14.5a6.5 6.5 0 0 1 3.5 5.5\"/>",
        ["user"] = "<circle cx=\"12\" cy=\"8\" r=\"4\"/><path d=\"M4 21a8 8 0 0 1 16 0\"/>",
        ["chart"] = "<path d=\"M3 3v18h18\"/><rect x=\"7\" y=\"12\" width=\"3\" height=\"6\" rx=\"1\"/><rect x=\"12\" y=\"8\" width=\"3\" height=\"10\" rx=\"1\"/><rect x=\"17\" y=\"5\" width=\"3\" height=\"13\" rx=\"1\"/>",
        ["alert"] = "<path d=\"M12 3l10 18H2L12 3z\"/><path d=\"M12 10v4\"/><path d=\"M12 17.5v.01\"/>",
        ["search"] = "<circle cx=\"11\" cy=\"11\" r=\"7\"/><path d=\"M20 20l-3.5-3.5\"/>",
        ["plus"] = "<path d=\"M12 5v14M5 12h14\"/>",
        ["edit"] = "<path d=\"M4 20h4L19 9l-4-4L4 16v4z\"/><path d=\"M14 6l4 4\"/>",
        ["trash"] = "<path d=\"M4 7h16\"/><path d=\"M10 11v6M14 11v6\"/><path d=\"M6 7l1 13h10l1-13\"/><path d=\"M9 7V4h6v3\"/>",
        ["eye"] = "<path d=\"M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7S2 12 2 12z\"/><circle cx=\"12\" cy=\"12\" r=\"3\"/>",
        ["check"] = "<path d=\"M5 12.5l4.5 4.5L19 7.5\"/>",
        ["x"] = "<path d=\"M6 6l12 12M18 6L6 18\"/>",
        ["logout"] = "<path d=\"M15 4h4a1 1 0 0 1 1 1v14a1 1 0 0 1-1 1h-4\"/><path d=\"M10 17l-5-5 5-5\"/><path d=\"M5 12h11\"/>",
        ["shield"] = "<path d=\"M12 3l8 3v6c0 5-3.5 8-8 9-4.5-1-8-4-8-9V6l8-3z\"/><path d=\"M9 12l2 2 4-4\"/>",
        ["download"] = "<path d=\"M12 4v11\"/><path d=\"M7 10l5 5 5-5\"/><path d=\"M4 20h16\"/>",
        ["upload"] = "<path d=\"M12 20V9\"/><path d=\"M7 14l5-5 5 5\"/><path d=\"M4 4h16\"/>",
        ["menu"] = "<path d=\"M4 6h16M4 12h16M4 18h16\"/>",
        ["chevron"] = "<path d=\"M9 6l6 6-6 6\"/>",
        ["clock"] = "<circle cx=\"12\" cy=\"12\" r=\"9\"/><path d=\"M12 7v5l3 2\"/>",
        ["package-check"] = "<path d=\"M21 8l-9-5-9 5 9 5 9-5z\"/><path d=\"M3 8v8l9 5\"/><path d=\"M21 8v4\"/><path d=\"M15 18l2 2 4-4\"/>",
        ["refresh"] = "<path d=\"M20 11a8 8 0 0 0-14.9-3\"/><path d=\"M4 4v4h4\"/><path d=\"M4 13a8 8 0 0 0 14.9 3\"/><path d=\"M20 20v-4h-4\"/>",
        ["file"] = "<path d=\"M14 3H6a1 1 0 0 0-1 1v16a1 1 0 0 0 1 1h12a1 1 0 0 0 1-1V8l-5-5z\"/><path d=\"M14 3v5h5\"/><path d=\"M9 13h6M9 17h6\"/>",
        ["home"] = "<path d=\"M3 11l9-7 9 7\"/><path d=\"M5 10v10h14V10\"/><path d=\"M10 20v-6h4v6\"/>",
        ["sparkles"] = "<path d=\"M12 3l1.8 4.7 4.7 1.8-4.7 1.8L12 16l-1.8-4.7-4.7-1.8 4.7-1.8L12 3z\"/><path d=\"M19 15l.8 2.2 2.2.8-2.2.8L19 21l-.8-2.2-2.2-.8 2.2-.8L19 15z\"/>",
        ["trend-up"] = "<path d=\"M3 17l6-6 4 4 8-8\"/><path d=\"M15 7h6v6\"/>",
        ["trend-down"] = "<path d=\"M3 7l6 6 4-4 8 8\"/><path d=\"M15 17h6v-6\"/>",
        ["phone"] = "<path d=\"M5 4h4l2 5-2.5 1.5a11 11 0 0 0 5 5L15 13l5 2v4a2 2 0 0 1-2 2A16 16 0 0 1 3 6a2 2 0 0 1 2-2z\"/>",
        ["mail"] = "<rect x=\"3\" y=\"5\" width=\"18\" height=\"14\" rx=\"2\"/><path d=\"M3 7l9 6 9-6\"/>",
        ["filter"] = "<path d=\"M3 5h18l-7 8v6l-4 2v-8L3 5z\"/>",
        ["inbox"] = "<path d=\"M3 13l3-8h12l3 8v6H3v-6z\"/><path d=\"M3 13h5l1 3h6l1-3h5\"/>",
        ["zap"] = "<path d=\"M13 2L4 14h7l-1 8 9-12h-7l1-8z\"/>",
        ["building"] = "<rect x=\"4\" y=\"3\" width=\"16\" height=\"18\" rx=\"1\"/><path d=\"M9 7h1M14 7h1M9 11h1M14 11h1M9 15h1M14 15h1\"/><path d=\"M10 21v-3h4v3\"/>",
        ["scan"] = "<path d=\"M4 8V5a1 1 0 0 1 1-1h3M16 4h3a1 1 0 0 1 1 1v3M20 16v3a1 1 0 0 1-1 1h-3M8 20H5a1 1 0 0 1-1-1v-3\"/><path d=\"M7 12h10\"/>",
        ["arrow-right"] = "<path d=\"M5 12h14M13 6l6 6-6 6\"/>",
        ["arrow-left"] = "<path d=\"M19 12H5M11 6l-6 6 6 6\"/>",
        ["lock"] = "<rect x=\"5\" y=\"11\" width=\"14\" height=\"10\" rx=\"2\"/><path d=\"M8 11V7a4 4 0 0 1 8 0v4\"/>",
        ["route"] = "<circle cx=\"6\" cy=\"19\" r=\"2\"/><circle cx=\"18\" cy=\"5\" r=\"2\"/><path d=\"M8 19h7a3.5 3.5 0 0 0 0-7H9a3.5 3.5 0 0 1 0-7h7\"/>",
        ["printer"] = "<path d=\"M7 9V3h10v6\"/><rect x=\"3\" y=\"9\" width=\"18\" height=\"8\" rx=\"2\"/><path d=\"M7 14h10v7H7z\"/>",
        ["undo"] = "<path d=\"M9 14L4 9l5-5\"/><path d=\"M4 9h11a5 5 0 0 1 0 10h-3\"/>",
        ["star"] = "<path d=\"M12 3l2.7 5.6 6.1.9-4.4 4.3 1 6.1L12 17l-5.4 2.9 1-6.1-4.4-4.3 6.1-.9L12 3z\"/>",
    };
}
