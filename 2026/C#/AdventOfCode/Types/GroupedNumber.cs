namespace AdventOfCode.Types
{
    /// <summary>
    /// A distinct value and how many times it appears.
    /// </summary>
    /// <param name="Value">The number.</param>
    /// <param name="Count">How many times the number appears.</param>
    internal record GroupedNumber<T>(T Value, int Count);
}
