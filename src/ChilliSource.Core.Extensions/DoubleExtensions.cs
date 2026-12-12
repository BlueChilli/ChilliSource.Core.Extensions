namespace ChilliSource.Core.Extensions;

/// <summary>
/// Double extensions.
/// </summary>
public static class DoubleExtensions
{
    /// <summary>
    /// True when <paramref name="value"/> is strictly between <paramref name="min"/> and <paramref name="max"/> (both bounds excluded).
    /// </summary>
    public static bool Between(this double value, double min, double max)
    {
        return value > min && value < max;
    }
}
