using System;
using System.Collections.Generic;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class AnalyticsEvent
    {
        private readonly List<AnalyticsParameter> _parameters = new();

        public AnalyticsEvent(string name)
        {
            Name = name;
        }

        public string Name { get; }
        public IReadOnlyList<AnalyticsParameter> Parameters => _parameters;

        public AnalyticsEvent Add(string name, string value)
            => Add(new AnalyticsParameter(name, value));

        public AnalyticsEvent Add(string name, int value)
            => Add(new AnalyticsParameter(name, (long)value));

        public AnalyticsEvent Add(string name, long value)
            => Add(new AnalyticsParameter(name, value));

        public AnalyticsEvent Add(string name, double value)
            => Add(new AnalyticsParameter(name, value));

        public AnalyticsEvent Add(string name, bool value)
            => Add(new AnalyticsParameter(name, value ? 1L : 0L));

        public AnalyticsEvent Add(string name, Enum value)
            => Add(new AnalyticsParameter(name, value.ToAnalyticsValue()));

        public AnalyticsEvent Add(AnalyticsParameter parameter)
        {
            var index = IndexOf(parameter.Name);
            if (index >= 0)
                _parameters[index] = parameter;
            else
                _parameters.Add(parameter);

            return this;
        }

        public bool Has(string name)
            => IndexOf(name) >= 0;

        public override string ToString()
            => _parameters.Count == 0 ? Name : $"{Name} ({string.Join(", ", _parameters)})";

        private int IndexOf(string name)
            => _parameters.FindIndex(parameter => parameter.Name == name);
    }
}
