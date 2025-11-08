
namespace CurrencyConverter.Models
{
    public class CurrencyModel
    {
        public decimal Amount { get; set; }
        public string FromCurrency { get; set; } = "USD";
        public string ToCurrency { get; set; } = "EUR";
        public decimal? ConvertedAmount { get; set; }
        
        public Dictionary<string, string> CurrencyList { get; set; } = new Dictionary<string, string>
        {
            { "USD", "US Dollar" },
            { "EUR", "Euro" },
            { "RUB", "Russian Ruble" },
            { "GBP", "British Pound" },
            { "JPY", "Japanese Yen" },
            { "CNY", "Chinese Yuan" },
            { "CAD", "Canadian Dollar" },
            { "AUD", "Australian Dollar" }
        };
        
        public Dictionary<string, decimal> ExchangeRates { get; set; } = new Dictionary<string, decimal>
        {
            { "USD", 1.0m },
            { "EUR", 0.85m },
            { "RUB", 75.0m },
            { "GBP", 0.73m },
            { "JPY", 110.0m },
            { "CNY", 6.45m },
            { "CAD", 1.25m },
            { "AUD", 1.35m }
        };
    }
}
