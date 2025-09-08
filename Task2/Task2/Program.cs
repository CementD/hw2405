using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;

class SearchEngineSaver
{
    static async Task Main()
    {
        using HttpClient client = new HttpClient();

        while (true)
        {
            Console.Write("\nEnter search query (or 'exit' to quit): ");
            string query = Console.ReadLine();
            if (query.ToLower() == "exit") break;

            string encoded = HttpUtility.UrlEncode(query);
            string searchUrl = $"https://www.bing.com/search?q={encoded}";

            try
            {
                string html = await client.GetStringAsync(searchUrl);
                File.WriteAllText("search_results_bing.html", html);
                Console.WriteLine("Search results saved to search_results_bing.html");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}