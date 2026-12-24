namespace SBabchuk.Runtime.Advertisement
{
    public readonly struct AdRevenue
    {
        public AdRevenue(string platform, string source, AdType adType, string adUnitName, double value, string currency)
        {
            Platform = platform;
            Source = source;
            AdType = adType;
            AdUnitName = adUnitName;
            Value = value;
            Currency = currency;
        }

        public string Platform { get; }
        public string Source { get; }
        public AdType AdType { get; }
        public string AdUnitName { get; }
        public double Value { get; }
        public string Currency { get; }
    }
}
