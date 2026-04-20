using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net.Http;
using System.Threading.Tasks;
using HtmlAgilityPack;
using System.Text;
using ConsoleApp2;
using System.Text.Json;
using System.IO;
using ConsoleApp2.Common.Model;
using ConsoleApp2.Common;
using System.Linq;
using ConsoleApp2.DataFetchProcess.NDTV_Profit;
using ConsoleApp2.Article_Analyzer;


class Program
{
    static string hosturlUrl = "https://www.moneycontrol.com/";
    static async Task Main(string[] args)
    {
        var articleFeedback = new ArticleFeedback();
        //var ndtvProfit = await NDTVProfitDataFetcher.NDTVProfit_FetchStoryUrlAsync();
        //var liveMintArticles = await LiveMintNewsFetcher.FetchNews();
        //await GoogleTrendsScraper.FetchTrendsColumnDataAsync("https://trends.google.com/trending?geo=IN&hours=48&category=10","LawGovernmentTrends.json");
        //await GoogleTrendsScraper.FetchTrendsColumnDataAsync("https://trends.google.com/trending?geo=IN&hours=48&category=3", "Business.json");
        //List<string> trendTitles = new List<string>();
        //getTrends(trendTitles, "LawGovernmentTrends.json");
        //getTrends(trendTitles, "Business.json");
        var articles = await ScrapeMoneyControlNews(hosturlUrl);
        //articles.AddRange(liveMintArticles);
        //articles.AddRange(ndtvProfit);
        foreach (var article in articles)
        {
            article.Sector = GetSector.ClassifySector(article.Title);
            article.Summary = await SummarizeText(article.Content);
            //article.Summary = article.Content;
            //article.Importance = await GoogleAITextGenerator.AnalyzeHashtagsWithGeminiAI(article);
            //article.Importance = ArticleAnalyzer.Analyze(article).IsImportant.ToString();
            var Importance = await articleFeedback.FetchApiResponseAsync(article.Title);
            article.Importance = Importance[0].predicted_sentiment;
            article.is_stock_market_relevant = Importance[0].is_stock_market_relevant.ToString();
            article.relevance_score = Importance[0].relevance_score;
        }

        DatabaseCode.InsertArticlesIntoDatabase(articles);
    }
    private static List<string> getTrends(List<string> resultList, string filePath)
    {
        string jsonContent = File.ReadAllText(filePath);
        var trendTitles = JsonSerializer.Deserialize<List<string>>(jsonContent);
        return resultList;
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
            var newsNodes = htmlDocument.DocumentNode.SelectNodes("//div[contains(@class, 'ltsnewsbx')]");
            if (newsNodes != null)
            {
                foreach (var node in newsNodes)
                {
                    var anchorNodes = node.SelectNodes(".//li/a");
                    foreach (var anchor in anchorNodes)
                    {
                        var titleNode = anchor;
                        var linkNode = titleNode;
                        if (titleNode != null && linkNode != null)
                        {
                            string title = titleNode.InnerText.Trim();
                            string link = linkNode.GetAttributeValue("href", string.Empty).Trim();
                            DateTime publicationDate = DateTime.Now;
                            link = (link != "#" && !isURL(link)) ? hosturlUrl + link : link;
                            // Fetch the full article content
                            if (!(link.Contains("javascript:;") && !(link.Contains("#"))))
                            {
                                string content = await FetchArticleContent(link);
                                if (!string.IsNullOrEmpty(content))
                                    articles.Add(new NewsArticle
                                    {
                                        Title = title,
                                        Link = link,
                                        Content = content,
                                        InfoSource = "MoneyControl",
                                        PublicationDate = publicationDate
                                    });
                            }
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
            return await GoogleAITextGenerator.CreateContentWithGeminiAI("Act as an experienced content creator.Based on your comprehensive analysis of current market conditions, historical data, and emerging trends, write content with detailed analysis with high accuracy and objective in Hinglish with imapact on Indian Stock Market with Hash Tags and dont mention any narrative content like Okay, let's break down how to write impactful Hinglish content and just make it simple content wiht more hindi and less English like human talk in general and topic is " + contentNode?.InnerText.Trim());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching article content: {ex.Message} {url}");
            return string.Empty;
        }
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

}


public class AISummerize
{
    public string summary { get; set; }
}

