using System.Globalization;

namespace SBabchuk.Runtime.Analytics
{
    public readonly struct AnalyticsParameter
    {
        private const string DoubleFormat = "0.######";

        public AnalyticsParameter(string name, string value)
        {
            Name = name;
            Type = AnalyticsParameterType.String;
            StringValue = value ?? string.Empty;
            LongValue = 0;
            DoubleValue = 0;
        }

        public AnalyticsParameter(string name, long value)
        {
            Name = name;
            Type = AnalyticsParameterType.Long;
            StringValue = null;
            LongValue = value;
            DoubleValue = 0;
        }

        public AnalyticsParameter(string name, double value)
        {
            Name = name;
            Type = AnalyticsParameterType.Double;
            StringValue = null;
            LongValue = 0;
            DoubleValue = value;
        }

        public string Name { get; }
        public AnalyticsParameterType Type { get; }
        public string StringValue { get; }
        public long LongValue { get; }
        public double DoubleValue { get; }

        public override string ToString()
            => $"{Name}={FormatValue()}";

        private string FormatValue()
            => Type switch
            {
                AnalyticsParameterType.Long => LongValue.ToString(CultureInfo.InvariantCulture),
                AnalyticsParameterType.Double => DoubleValue.ToString(DoubleFormat, CultureInfo.InvariantCulture),
                _ => StringValue
            };
    }
}
