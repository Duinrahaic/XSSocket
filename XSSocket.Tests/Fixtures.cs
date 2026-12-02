namespace XSSocket.Tests;

internal static class Fixtures
{
    /// <summary>XSOverlay 1.0.720's built-in default settings, as sent in <c>UpdateSettings</c>.</summary>
    public static string DefaultSettings => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "DefaultSettings-1.0.720.json"));
}
