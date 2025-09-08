using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using HtmlAgilityPack;
using System.Web;

class GutenbergSearch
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
            string searchUrl = $"https://www.gutenberg.org/ebooks/search/?query={encoded}";

            try
            {
                string html = await client.GetStringAsync(searchUrl);
                File.WriteAllText("gutenberg_search.html", html);
                Console.WriteLine("Search results saved to gutenberg_search.html");

                HtmlDocument doc = new HtmlDocument();
                doc.LoadHtml(html);
                var bookNodes = doc.DocumentNode.SelectNodes("//li[@class='booklink']");

                if (bookNodes == null || bookNodes.Count == 0)
                {
                    Console.WriteLine("No results found.");
                    continue;
                }

                for (int i = 0; i < Math.Min(2, bookNodes.Count); i++)
                {
                    var linkNode = bookNodes[i].SelectSingleNode(".//a");
                    string href = linkNode.GetAttributeValue("href", "");
                    string bookId = href.Split('/')[2];
                    string textUrl = $"https://www.gutenberg.org/files/{bookId}/{bookId}-0.txt";

                    string bookText = await client.GetStringAsync(textUrl);
                    File.WriteAllText($"book_{i + 1}_{bookId}.txt", bookText);
                    Console.WriteLine($"Book {i + 1} saved.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}