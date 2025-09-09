using HtmlAgilityPack;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.DataFetchProcess.NDTV_Profit
{
    public class NDTVProfitDataFetcher
    {
        public static async Task<string> NDTVProfit_FetchStoryUrlAsync()
        {
            string apiUrl = "https://www.ndtvprofit.com/route-data.json?path=%2F";
            using (var httpClient = new HttpClient())
            {
                var json = await httpClient.GetStringAsync(apiUrl);
                var model = JsonConvert.DeserializeObject<NDTVProfitModel>(json);

                // Access the story object
                Story story = null;
                string slug = null;

                // The story object is typically found at model.config.features.story
                if (model?.config?.features?.story != null)
                {
                    story = model.config.features.story;
                    slug = story.slug;
                }

                // Construct the story URL (assuming NDTV uses /story/{slug})
                if (!string.IsNullOrEmpty(slug))
                {
                    string storyUrl = $"https://www.ndtvprofit.com/{slug}";
                    await FetchStoryContentAsync(storyUrl);
                    return storyUrl;
                }
            }
            return null;
        }
        private static async Task<string> FetchStoryContentAsync(string storyUrl)
        {
            if (string.IsNullOrEmpty(storyUrl))
                return null;

            using (var httpClient = new HttpClient())
            {
                var html = await httpClient.GetStringAsync(storyUrl);

                var htmlDoc = new HtmlDocument();
                htmlDoc.LoadHtml(html);

                // Find the first element with class "story-page container"
                var node = htmlDoc.DocumentNode
                    .SelectSingleNode("//*[contains(@class, 'story-page container')]");

                if (node != null)
                {
                    // Return the inner HTML or text as needed
                    return node.InnerHtml;
                }
            }
            return null;
        }
    }
}
