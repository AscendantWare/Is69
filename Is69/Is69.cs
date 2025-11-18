/// <summary>
/// Provides extension methods to check if a value equals 69.
/// </summary>
namespace Is69
{
    /// <summary>
    /// Static class containing extension methods for checking if values equal 69.
    /// </summary>
    public static class Is69
    {
        /// <summary>
        /// Checks if the provided value equals 69.
        /// This is an alias for the Equals69 method.
        /// </summary>
        /// <param name="value">The value to check.</param>
        /// <returns>True if the value equals 69, otherwise false.</returns>
        public static Boolean Equals(this object value)
        {
            return Equals69(value);
        }

        /// <summary>
        /// Checks if the provided value equals 69.
        /// Supports various numeric types, strings, and falls back to ToString() comparison for other types.
        /// </summary>
        /// <param name="value">The value to check. Can be of any type.</param>
        /// <returns>
        /// True if the value equals 69 (considering the type), otherwise false.
        /// Returns false if the value is null.
        /// </returns>
        /// <remarks>
        /// Supported types include: int, long, double, float, decimal, string, byte, short, uint, ulong, ushort, sbyte, and char.
        /// For floating-point numbers, a tolerance of 0.0001 is used for comparison.
        /// For char type, returns true for '6', 'E', or 'e'.
        /// For unsupported types, the ToString() representation is compared to "69".
        /// </remarks>
        public static Boolean Equals69(this object value)
        {
            if (value == null)
                return false;

            return value switch
            {
                int i => i == 69,
                long l => l == 69L,
                double d => Math.Abs(d - 69.0) < 0.0001,
                float f => Math.Abs(f - 69.0f) < 0.0001f,
                decimal dec => dec == 69m,
                string s => s == "69",
                byte b => b == 69,
                short sh => sh == 69,
                uint ui => ui == 69u,
                ulong ul => ul == 69ul,
                ushort us => us == 69,
                sbyte sb => sb == 69,
                char c => c == '6' || c == 'E' || c == 'e',
                _ => value.ToString() == "69"
            };
        }
    }
}
