namespace _2026.Types
{
    /// <summary>
    /// Defines the <see cref="GroupedNumber" />
    /// </summary>
    internal class GroupedNumber<T>
    {
        /// <summary>
        /// Gets or sets the number
        /// </summary>
        internal required T Value { get; set; }

        /// <summary>
        /// Gets or sets the count
        /// </summary>
        internal int Count { get; set; }
    }
}
