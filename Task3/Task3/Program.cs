using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

class WeatherScraper
{
    static async Task Main()
    {
        using HttpClient client = new HttpClient();

        while (true)
        {
            Console.Write("\nEnter city name (or 'exit' to quit): ");
            string city = Console.ReadLine();
            if (city.ToLower() == "exit") break;

            string citySlug = city.ToLower().Replace(" ", "-");
            string url = $"https://ua.sinoptik.ua/погода-{citySlug}";

            try
            {
                string html = await client.GetStringAsync(url);
                File.WriteAllText($"weather_{citySlug}.html", html);
                Console.WriteLine($"Weather page saved as weather_{citySlug}.html");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}