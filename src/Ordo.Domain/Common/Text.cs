namespace Ordo.Domain.Common;

internal static class Text
{
    public static string Required(string? value, int maxLength, string field)
    {
        var text = value?.Trim() ?? "";
        if (text.Length == 0)
            throw new DomainException($"{field}_required", $"The value of '{field}' is required.");
        return Limited(text, maxLength, field);
    }

    public static string? Optional(string? value, int maxLength, string field) =>
        string.IsNullOrWhiteSpace(value) ? null : Limited(value.Trim(), maxLength, field);

    private static string Limited(string text, int maxLength, string field) =>
        text.Length <= maxLength
            ? text
            : throw new DomainException($"{field}_too_long", $"The value of '{field}' exceeds {maxLength} characters.");
}
