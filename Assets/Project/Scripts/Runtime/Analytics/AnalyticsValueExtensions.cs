using System;
using System.Text;

namespace SBabchuk.Runtime.Analytics
{
    public static class AnalyticsValueExtensions
    {
        private const char Separator = '_';

        public static string ToAnalyticsValue(this Enum value)
            => value == null ? string.Empty : value.ToString().ToAnalyticsValue();

        public static string ToAnalyticsValue(this string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            var builder = new StringBuilder(value.Length);
            var previous = Separator;

            foreach (var symbol in value)
            {
                if (!char.IsLetterOrDigit(symbol) || StartsWord(previous, symbol))
                    AppendSeparator(builder);

                if (char.IsLetterOrDigit(symbol))
                    builder.Append(char.ToLowerInvariant(symbol));

                previous = symbol;
            }

            return builder.ToString().TrimEnd(Separator);
        }

        private static bool StartsWord(char previous, char symbol)
            => (char.IsUpper(symbol) && !char.IsUpper(previous))
               || (char.IsDigit(symbol) && !char.IsDigit(previous));

        private static void AppendSeparator(StringBuilder builder)
        {
            if (builder.Length > 0 && builder[builder.Length - 1] != Separator)
                builder.Append(Separator);
        }
    }
}
