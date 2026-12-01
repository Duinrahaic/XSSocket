namespace XSSocket;

/// <summary>
/// Argument checks that work on every target, including .NET Standard 2.1 for Unity.
/// </summary>
internal static class Guard
{
    public static void NotNullOrWhiteSpace(string? value, string name)
    {
        if (value is null)
            throw new ArgumentNullException(name);
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("The value cannot be empty or whitespace.", name);
    }

    public static void NotNullOrEmpty(string? value, string name)
    {
        if (value is null)
            throw new ArgumentNullException(name);
        if (value.Length == 0)
            throw new ArgumentException("The value cannot be empty.", name);
    }

    public static void InRange(int value, int min, int max, string name)
    {
        if (value < min || value > max)
            throw new ArgumentOutOfRangeException(name, value, $"The value must be between {min} and {max}.");
    }
}
