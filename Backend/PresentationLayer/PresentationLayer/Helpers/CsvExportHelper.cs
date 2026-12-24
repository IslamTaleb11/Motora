using System.Text;

namespace PresentationLayer.Helpers;

/// <summary>
/// Shared CSV writer used by table export endpoints.
/// </summary>
public static class CsvExportHelper
{
    public static string Escape(string? value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        return $"\"{value.Replace("\"", "\"\"")}\"";
    }

    public static byte[] Build<T>(IEnumerable<string> headers, IEnumerable<T> items, Func<T, string[]> map)
    {
        var builder = new StringBuilder();
        builder.AppendLine(string.Join(",", headers.Select(Escape)));

        foreach (var item in items)
        {
            builder.AppendLine(string.Join(",", map(item).Select(Escape)));
        }

        return Encoding.UTF8.GetBytes(builder.ToString());
    }

    public static string FormatDate(DateTime? value) => value?.ToString("o") ?? string.Empty;

    public static string FormatDate(DateOnly? value) => value?.ToString("yyyy-MM-dd") ?? string.Empty;
}
