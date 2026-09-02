using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using HtmlAgilityPack;
using System.Text;
using ConsoleApp2;
using ConsoleApp2.Common.Model;
using ConsoleApp2.Common;
using ConsoleApp2.DataFetchProcess.NDTV_Profit;

class Program
{
    private const string HostUrl = "https://www.moneycontrol.com/";

    static async Task Main(string[] args)
    {
        var articleFeedback = new ArticleFeedback();
        var ndtvProfit = await NDTVProfitDataFetcher.NDTVProfit_FetchStoryUrlAsync();
        var liveMintArticles = await LiveMintNewsFetcher.FetchNews();

        var articles = await ScrapeMoneyControlNews(HostUrl);
        articles.AddRange(liveMintArticles);
        articles.AddRange(ndtvProfit);

        foreach (var article in articles)
        {
            article.Sector = GetSector.ClassifySector(article.Title);
            article.Summary = await SummarizeText(article.Content);
            var importance = await articleFeedback.FetchApiResponseAsync(article.Title);
            article.Importance = importance[0].predicted_sentiment;
            article.is_stock_market_relevant = importance[0].is_stock_market_relevant.ToString();
            article.relevance_score = importance[0].relevance_score;
        }

        DatabaseCode.InsertArticlesIntoDatabase(articles);
    }

    private static void AddCommonHeaders(HttpClient httpClient)
    {
        httpClient.DefaultRequestHeaders.Add("User-Agent", "PostmanRuntime/7.43.0");
        httpClient.DefaultRequestHeaders.Add("Accept", "text/html, application/xhtml+xml, application/xml;q=0.9, image/webp, */*;q=0.8");
        httpClient.DefaultRequestHeaders.Add("Connection", "keep-alive");
        httpClient.DefaultRequestHeaders.Add("Clear-Site-Data", "*");
        httpClient.DefaultRequestHeaders.Add("Keep-Alive", "timeout=5, max=200");
    }

    static async Task<List<NewsArticle>> ScrapeMoneyControlNews(string url)
    {
        var articles = new List<NewsArticle>();
        try
        {
            using (var httpClient = new HttpClient())
            {
                AddCommonHeaders(httpClient);
                var html = await httpClient.GetStringAsync(url);
                var htmlDocument = new HtmlDocument();
                htmlDocument.LoadHtml(html);
                var newsNodes = htmlDocument.DocumentNode.SelectNodes("//div[contains(@class, 'ltsnewsbx')]");
                if (newsNodes == null)
                    return articles;

                foreach (var node in newsNodes)
                {
                    var anchorNodes = node.SelectNodes(".//li/a");
                    if (anchorNodes == null)
                        continue;

                    foreach (var anchor in anchorNodes)
                    {
                        string title = anchor.InnerText.Trim();
                        string link = anchor.GetAttributeValue("href", string.Empty).Trim();
                        DateTime publicationDate = DateTime.Now;
                        link = (link != "#" && !IsUrl(link)) ? HostUrl + link : link;

                        if (link.Contains("javascript:;") || link.Contains("#"))
                            continue;

                        string content = await FetchArticleContent(link);
                        if (!string.IsNullOrEmpty(content))
                        {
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
            return articles;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error scraping news: {ex.Message} {url}");
            return articles;
        }
    }

    static bool IsUrl(string url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out _);
    }

    static async Task<string> FetchArticleContent(string url)
    {
        try
        {
            using (var httpClient = new HttpClient())
            {
                AddCommonHeaders(httpClient);
                var html = await httpClient.GetStringAsync(url);
                var htmlDocument = new HtmlDocument();
                htmlDocument.LoadHtml(html);

                var contentNode = htmlDocument.DocumentNode.SelectSingleNode("//div[contains(@id, 'contentdata')]");
                var prompt = "Act as an experienced content creator.Based on your comprehensive analysis of current market conditions, historical data, and emerging trends, write content with detailed analysis with high accuracy and objective in Hinglish with imapact on Indian Stock Market with Hash Tags and dont mention any narrative content like Okay, let's break down how to write impactful Hinglish content and just make it simple content wiht more hindi and less English like human talk in general and topic is " + contentNode?.InnerText.Trim();
                return await GoogleAITextGenerator.CreateContentWithGeminiAI(prompt);
            }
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
            return await GetSummaryFromAI(text);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error summarizing text: {ex.Message}");
            return string.Empty;
        }
    }

    private static async Task<string> GetSummaryFromAI(string text)
    {
        using (var client = new HttpClient())
        {
            client.BaseAddress = new Uri("https://api.smrzr.io/v1/");
            client.DefaultRequestHeaders.Add("User-Agent", "PostmanRuntime/7.43.0");
            client.DefaultRequestHeaders.Add("Accept", "*/*");
            client.DefaultRequestHeaders.Add("Connection", "keep-alive");
            var data = new StringContent(text, Encoding.UTF8, "raw/text");
            var result = await client.PostAsync("summarize?&num_sentences=5", data);
            var responseContent = await result.Content.ReadAsStringAsync();
            var response = Newtonsoft.Json.JsonConvert.DeserializeObject<AISummerize>(responseContent);
            return response.summary;
        }
    }
}


public class AISummerize
{
    public string summary { get; set; }
}

