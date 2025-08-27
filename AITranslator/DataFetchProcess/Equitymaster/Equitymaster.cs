using ConsoleApp2.Common.Model;
using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.DataFetchProcess.Equitymaster
{
    class EquityMaster
    {
        static string hosturlUrl = "https://www.equitymaster.com/";
        static async Task Execute()
        {
            var articles = await ScrapeMoneyControlNews(hosturlUrl);

            foreach (var article in articles)
            {
                article.Sector = ClassifySector(article.Title);
                article.Summary = await SummarizeText(article.Content);
            }

            InsertArticlesIntoDatabase(articles);
        }

        static async Task<List<NewsArticle>> ScrapeMoneyControlNews(string url)
        {
            try
            {
                var articles = new List<NewsArticle>();
                var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Add("User-Agent", "PostmanRuntime/7.43.0");
                httpClient.DefaultRequestHeaders.Add("Accept", "*/*");
                //httpClient.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate, br");
                httpClient.DefaultRequestHeaders.Add("Connection", "keep-alive");
                httpClient.DefaultRequestHeaders.Add("Clear-Site-Data", "*");
                httpClient.DefaultRequestHeaders.Add("Keep-Alive", "timeout=5, max=200");
                httpClient.DefaultRequestHeaders.Add("Accept", " text/html, application/xhtml+xml, application/xml;q=0.9, image/webp, */*;q=0.8");
                var html = await httpClient.GetStringAsync(url);
                var htmlDocument = new HtmlDocument();
                htmlDocument.LoadHtml(html);
                var newsNodes = htmlDocument.DocumentNode.SelectNodes("//div[contains(@class, 'middle')]/a");
                if (newsNodes != null)
                {
                    foreach (var node in newsNodes)
                    {
                        var titleNode = node.SelectSingleNode(".//li/a");
                        var linkNode = titleNode;
                        if (titleNode != null && linkNode != null)
                        {
                            string title = titleNode.InnerText.Trim();
                            string link = linkNode.GetAttributeValue("href", string.Empty).Trim();
                            DateTime publicationDate = DateTime.Now;
                            link = (link != "#" && !isURL(link)) ? hosturlUrl + link : link;
                            // Fetch the full article content
                            if (!(link.Contains("javascript:;") || link == "#"))
                            {
                                string content = await FetchArticleContent(link);
                                if (!string.IsNullOrEmpty(content))
                                    articles.Add(new NewsArticle
                                    {
                                        Title = title,
                                        Link = link,
                                        Content = content,
                                        PublicationDate = publicationDate
                                    });
                            }
                        }
                    }
                }
                return articles;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error scraping news: {ex.Message} {url}");
                return new List<NewsArticle>();
            }
        }
        static bool isURL(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out _);
        }
        static async Task<string> FetchArticleContent(string url)
        {
            var httpClient = new HttpClient();
            try
            {
                httpClient.DefaultRequestHeaders.Add("User-Agent", "PostmanRuntime/7.43.0");
                httpClient.DefaultRequestHeaders.Add("Accept", "*/*");
                httpClient.DefaultRequestHeaders.Add("Connection", "keep-alive");
                httpClient.DefaultRequestHeaders.Add("Clear-Site-Data", "*");
                httpClient.DefaultRequestHeaders.Add("Keep-Alive", "timeout=5, max=200");
                httpClient.DefaultRequestHeaders.Add("Accept", " text/html, application/xhtml+xml, application/xml;q=0.9, image/webp, */*;q=0.8");
                var html = await httpClient.GetStringAsync(url);
                var htmlDocument = new HtmlDocument();
                htmlDocument.LoadHtml(html);

                var contentNode = htmlDocument.DocumentNode.SelectSingleNode("//div[contains(@id, 'contentdata')]");
                //if (contentNode == null && (!(url.Contains("javascript:;") || url == "#") && !string.IsNullOrEmpty(url)))
                //{
                //    ScrapeMoneyControlNews(url);
                //}
                return contentNode?.InnerText.Trim();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching article content: {ex.Message} {url}");
                return string.Empty;
            }
        }

        static string ClassifySector(string title)
        {
            if (title.IndexOf("bank", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("finance", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Finance";

            if (title.IndexOf("technology", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("IT", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Technology";

            if (title.IndexOf("oil", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("energy", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Energy";

            if (title.IndexOf("pharma", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("healthcare", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("hospital", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Healthcare";

            if (title.IndexOf("auto", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("car", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("vehicle", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Automobile";

            if (title.IndexOf("FMCG", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("consumer goods", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("food", StringComparison.OrdinalIgnoreCase) >= 0)
                return "FMCG";

            if (title.IndexOf("real estate", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("property", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("construction", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Real Estate";

            if (title.IndexOf("telecom", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("communication", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("network", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Telecommunication";

            if (title.IndexOf("metal", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("mining", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("steel", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Metals & Mining";

            if (title.IndexOf("retail", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("ecommerce", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("shopping", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Retail";

            if (title.IndexOf("agriculture", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("farming", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("crop", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Agriculture";

            if (title.IndexOf("infrastructure", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("road", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("bridge", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Infrastructure";

            if (title.IndexOf("media", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("entertainment", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("film", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Media & Entertainment";

            if (title.IndexOf("power", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("electricity", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("renewable", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Power";

            if (title.IndexOf("chemical", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("fertilizer", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("paint", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Chemical";

            if (title.IndexOf("textile", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("fabric", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("clothing", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Textile";

            return "General";
        }


        static async Task<string> SummarizeText(string text)
        {
            try
            {
                if (string.IsNullOrEmpty(text))
                    return string.Empty;
                var summary = await GetSummaryFromAI(text);
                return summary;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error summarizing text: {ex.Message}");
                return string.Empty;
            }

        }

        private static async Task<string> GetSummaryFromAI(string text)
        {
            var client = new HttpClient();
            client.BaseAddress = new Uri("https://api.smrzr.io/v1/");
            client.DefaultRequestHeaders.Add("User-Agent", "PostmanRuntime/7.43.0");
            client.DefaultRequestHeaders.Add("Accept", "*/*");
            client.DefaultRequestHeaders.Add("Connection", "keep-alive");
            var data = new System.Net.Http.StringContent(text, Encoding.UTF8, "raw/text");
            var result = await client.PostAsync("summarize?&num_sentences=5", data);
            var responseContent = await result.Content.ReadAsStringAsync();
            var response = Newtonsoft.Json.JsonConvert.DeserializeObject<AISummerize>(responseContent);
            return response.summary;
        }

        static void InsertArticlesIntoDatabase(List<NewsArticle> articles)
        {
            string connectionString = "Data Source=SWADESH-PC\\SQLEXPRESS;Initial Catalog=master;Integrated Security=True";
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                foreach (var article in articles)
                {
                    var command = new SqlCommand(@"
                    IF NOT EXISTS (SELECT 1 FROM NewsArticles WHERE Title = @Title AND Link = @Link)
                    BEGIN
                        INSERT INTO NewsArticles (Title, Link, Sector, Summary, PublicationDate) VALUES (@Title, @Link, @Sector, @Summary, @PublicationDate)
                    END", connection);

                    command.Parameters.AddWithValue("@Title", article.Title);
                    command.Parameters.AddWithValue("@Link", article.Link);
                    command.Parameters.AddWithValue("@Sector", article.Sector);
                    command.Parameters.AddWithValue("@Summary", article?.Summary ?? "");
                    command.Parameters.AddWithValue("@PublicationDate", article.PublicationDate);

                    command.ExecuteNonQuery();
                }
            }
        }
    }
    public class AISummerize
    {
        public string summary { get; set; }
    }
}
