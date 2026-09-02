using HtmlAgilityPack;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using OpenQA.Selenium.DevTools.V134.Extensions;
using ConsoleApp2.Common.Model;
using Tweetinvi.Core.Events;

namespace ConsoleApp2.DataFetchProcess.NDTV_Profit
{
    public class NDTVProfitDataFetcher
    {
        public static async Task<List<NewsArticle>> NDTVProfit_FetchStoryUrlAsync()
        {
            try
            {
                List<NewsArticle> articles = new List<NewsArticle>();
                string apiUrl = "https://www.ndtvprofit.com/route-data.json?path=%2F";
                using (var httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Add("User-Agent", "PostmanRuntime/7.43.0");
                    httpClient.DefaultRequestHeaders.Add("Accept", "*/*");
                    //httpClient.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate, br");
                    httpClient.DefaultRequestHeaders.Add("Connection", "keep-alive");
                    httpClient.DefaultRequestHeaders.Add("Clear-Site-Data", "*");
                    httpClient.DefaultRequestHeaders.Add("Keep-Alive", "timeout=5, max=200");
                    httpClient.DefaultRequestHeaders.Add("Accept", " text/html, application/xhtml+xml, application/xml;q=0.9, image/webp, */*;q=0.8");
                    var json = await httpClient.GetStringAsync(apiUrl);
                    var jObject = JObject.Parse(json);

                    // Example: Check if the expected path exists and is not null  
                    var widthToken = jObject.SelectToken("config.publisher.story-sponsor-logo.mobile.width");
                    if (widthToken == null || widthToken.Type == JTokenType.Null)
                    {
                        // Handle missing or null value  
                        // e.g., log, throw, or set a default  
                    }

                    // Deserialize the JSON into a model object  
                    var model = jObject.ToObject<NDTVProfitModel>();
                    // Access the story object  
                    Story story = null;
                    Section section = null;
                    string slug = null, title = null, sector = null;
                    DateTimeOffset validDateTimeOffset = DateTime.Now;
                    // The story object is typically found at model.config.features.story  
                    if (model?.data?.collection?.items != null)
                    {
                        List<Item> slugs = model?.data?.collection?.items;
                        foreach (Item item in slugs)
                        {
                            List<Item> nestedItems = item.items;
                            foreach (Item nestedItem in nestedItems)
                            {
                                story = nestedItem.story;
                                if (story != null)
                                {
                                    slug = story.slug;
                                    title = story.headline;
                                    sector = story.sections[0].name;
                                    break; // Exit the loop once we find the first non-null story  
                                }
                            }
                            if (!string.IsNullOrEmpty(slug) && !string.IsNullOrEmpty(sector))
                            {
                                string storyUrl = $"https://www.ndtvprofit.com/{slug}";
                                var resposne = await FetchStoryContentAsync(storyUrl);
                                if (resposne != null)
                                {
                                    if (story != null && story.lastpublishedat != null && story.lastpublishedat is long timestamp && timestamp >= -62135596800 && timestamp <= 253402300799)
                                    {
                                        validDateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(timestamp);
                                        // Proceed with the valid timestamp  
                                    }
                                    NewsArticle newsArticle = new NewsArticle
                                    {
                                        Title = title,
                                        Link = storyUrl,
                                        Summary = resposne,
                                        Content = resposne,
                                        PublicationDate = validDateTimeOffset.DateTime,
                                        InfoSource = "NDTVProfit"
                                    };
                                    articles.Add(newsArticle);
                                }
                            }
                        }
                    }

                    // Construct the story URL (assuming NDTV uses /story/{slug})  

                }
                return articles;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching story URLs: {ex.Message}");
                return new List<NewsArticle>();
            }
        }
        private static async Task<string> FetchStoryContentAsync(string storyUrl)
        {
            if (string.IsNullOrEmpty(storyUrl))
                return null;
            try
            {
                using (var httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Add("User-Agent", "PostmanRuntime/7.43.0");
                    httpClient.DefaultRequestHeaders.Add("Accept", "*/*");
                    //httpClient.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate, br");
                    httpClient.DefaultRequestHeaders.Add("Connection", "keep-alive");
                    httpClient.DefaultRequestHeaders.Add("Clear-Site-Data", "*");
                    httpClient.DefaultRequestHeaders.Add("Keep-Alive", "timeout=5, max=200");
                    httpClient.DefaultRequestHeaders.Add("Accept", " text/html, application/xhtml+xml, application/xml;q=0.9, image/webp, */*;q=0.8");

                    // Example: Check if the expected path exists and is not null  
                    var html = await httpClient.GetStringAsync(storyUrl);

                    var htmlDoc = new HtmlDocument();
                    htmlDoc.LoadHtml(html);

                    // Find the first element with class "print-story-card"
                    var node = htmlDoc.DocumentNode
                        .SelectSingleNode("//*[contains(@class, ' print-story-card')]");

                    if (node != null)
                    {
                        // Get only the plain text content, stripping all HTML tags
                        var plainText = node.InnerText;
                        return plainText.Trim();
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions (e.g., log the error)
                Console.WriteLine($"Error fetching story content: {ex.Message}");
            }
            return null;
        }

    }
}
