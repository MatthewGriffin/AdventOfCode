namespace AdventOfCode.Input
{
    /// <summary>
    /// Reads puzzle inputs from the 2026/input folder, which is copied next to the exe at build time.
    /// </summary>
    internal static class InputReader
    {
        /// <summary>
        /// Reads a file with one whole number per line.
        /// </summary>
        internal static int[] ReadNumbers(string fileName)
        {
            var path = Path.Combine(AppContext.BaseDirectory, "input", fileName);
            if (!File.Exists(path))
            {
                throw new FileNotFoundException(
                    $"Puzzle input not found. Save your input as 2026/input/{fileName} and rebuild.", path);
            }

            return [.. File.ReadLines(path)
                           .Where(line => !string.IsNullOrWhiteSpace(line))
                           .Select(line => int.Parse(line.Trim()))];
        }
    }
}
