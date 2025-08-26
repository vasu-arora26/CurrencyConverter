using System.Net.Http;
using System.Text.Json;

class Program
{
    static async Task Main()
    {
        Console.Write("Enter base currency (e.g. USD): ");
        string baseCurrency = Console.ReadLine() ?? "USD";

        Console.Write("Enter target currency (e.g. INR): ");
        string targetCurrency = Console.ReadLine() ?? "INR";

        Console.Write("Enter amount: ");
        decimal amount = decimal.Parse(Console.ReadLine() ?? "1");

        using var client = new HttpClient();
        string url = $"https://api.frankfurter.app/latest?amount={amount}&from={baseCurrency}&to={targetCurrency}";

        var response = await client.GetStringAsync(url);
        var json = JsonDocument.Parse(response).RootElement;

        if (json.TryGetProperty("rates", out JsonElement rates) &&
            rates.TryGetProperty(targetCurrency, out JsonElement rateElement))
        {
            decimal result = rateElement.GetDecimal();
            Console.WriteLine($"{amount} {baseCurrency} = {result} {targetCurrency}");
        }
        else
        {
            Console.WriteLine("Error: API did not return a valid result.");
            Console.WriteLine(response);
        }
    }
}
