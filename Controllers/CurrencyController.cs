
using Microsoft.AspNetCore.Mvc;
using CurrencyConverter.Models;

namespace CurrencyConverter.Controllers
{
    public class CurrencyController : Controller
    {
        public IActionResult Index()
        {
            var model = new CurrencyModel();
            return View(model);
        }
        
        [HttpPost]
        public IActionResult Convert(CurrencyModel model)
        {
            if (ModelState.IsValid && model.Amount > 0)
            {
                // Convert to USD first, then to target currency
                var fromRate = model.ExchangeRates[model.FromCurrency];
                var toRate = model.ExchangeRates[model.ToCurrency];
                
                var amountInUSD = model.Amount / fromRate;
                model.ConvertedAmount = amountInUSD * toRate;
                
                ViewBag.ConversionResult = $"{model.Amount:F2} {model.FromCurrency} = {model.ConvertedAmount:F2} {model.ToCurrency}";
            }
            else
            {
                ViewBag.Error = "Please enter a valid amount greater than 0";
            }
            
            return View("Index", model);
        }
    }
}
