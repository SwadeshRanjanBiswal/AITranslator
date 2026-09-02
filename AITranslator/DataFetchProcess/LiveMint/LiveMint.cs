using ConsoleApp2.Common.Model;
using ConsoleApp2.DataFetchProcess.LiveMint;
using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;


public class LiveMintNewsFetcher
{
    private static readonly HttpClient _httpClient = new HttpClient();

    public static async Task<List<NewsArticle>> FetchNews()
    {
        string newsApiUrl = "https://www.livemint.com/api/cms/page?url=/news";
        var articles = new List<NewsArticle>();
        try
        {
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "PostmanRuntime/7.43.0");
            _httpClient.DefaultRequestHeaders.Add("Accept", "*/*");
            //httpClient.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate, br");
            _httpClient.DefaultRequestHeaders.Add("Connection", "keep-alive");
            _httpClient.DefaultRequestHeaders.Add("Clear-Site-Data", "*");
            _httpClient.DefaultRequestHeaders.Add("Keep-Alive", "timeout=5, max=200");
            _httpClient.DefaultRequestHeaders.Add("Accept", " text/html, application/xhtml+xml, application/xml;q=0.9, image/webp, */*;q=0.8");
            string jsonResponse = await _httpClient.GetStringAsync(newsApiUrl);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = false
            };

            LivemintResponse apiResponse = JsonSerializer.Deserialize<LivemintResponse>(jsonResponse, options);

            if (apiResponse?.content == null)
            {
                Console.WriteLine("Could not parse the API response or no sections found.");
                return null;
            }

            List<string> newsUrls = new List<string>();
            if (apiResponse?.content == null)
            {
                Console.WriteLine("Could not parse the API response or no sections found.");
                return null;
            }

            var newsInfoList = new List<(string Title, string CanonicalUrl, string LastPublishedDate)>();
            foreach (var item in apiResponse.content)
            {
                string title = item.title;
                string canonicalUrl = item.metadata?.canonicalUrl;
                string lastPublishedDate = item.lastPublishedDate;

                newsInfoList.Add((title, canonicalUrl, lastPublishedDate));
            }
            foreach (var news in newsInfoList)
            {
                if (string.IsNullOrWhiteSpace(news.CanonicalUrl))
                    continue;
                string htmlContent = await FetchHtmlContentAsync(news.CanonicalUrl);
                var htmlDocument = new HtmlDocument();
                htmlDocument.LoadHtml(htmlContent);
                string content = string.Empty;
                var newsNodes = htmlDocument.DocumentNode.SelectNodes("//div[contains(@class, 'storyContent')]");
                if (newsNodes != null)
                {
                    foreach (var node in newsNodes)
                    {
                        var contentNode = node.SelectNodes(".//div[contains(@class, 'storyParagraph')]");
                        if (contentNode != null)
                        {
                            foreach (var article in contentNode)
                            {
                                content += article.InnerText.Trim() + "\n";
                            }
                        }
                    }
                }
                NewsArticle newsArticle = new NewsArticle
                {
                    Title = news.Title,
                    Link = news.CanonicalUrl,
                    Summary = content,
                    Content = content,
                    PublicationDate = DateTime.Parse(news.LastPublishedDate),
                    InfoSource = "LiveMint"
                };
                articles.Add(newsArticle);
            }
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine($"Network error: {e.Message}");
        }
        catch (JsonException e)
        {
            Console.WriteLine($"JSON parsing error: {e.Message}");
            Console.WriteLine("Please check the JSON structure against the defined classes.");
        }
        catch (Exception e)
        {
            Console.WriteLine($"An unexpected error occurred: {e.Message}");
        }
        return articles;
    }
    public static async Task<string> FetchHtmlContentAsync(string url)
    {
        try
        {
            return await _httpClient.GetStringAsync(url);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching HTML content from {url}: {ex.Message}");
            return null;
        }
    }
}
