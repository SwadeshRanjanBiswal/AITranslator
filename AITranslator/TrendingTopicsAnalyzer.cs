using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tweetinvi;
using Tweetinvi.Models;
using Tweetinvi.Parameters;

namespace ConsoleApp2
{
    public static class TrendingTopicsAnalyzer
    {
        private static readonly string TwitterApiKey = "nmBQtNuXSY9UwKdRT7gJi8XBd";
        private static readonly string TwitterApiSecret = "T9ppcITCG8j575ampjH6aLpoMBEfpIVRjM0LdWBnadeLwv62O2";
        private static readonly string TwitterAccessToken = "528244334-Ryjy1uXwIJhLcjG6ntCYpK4Cy9ncR0aHtT5ekWQ6";
        private static readonly string TwitterAccessSecret = "RK46UCcRZdzP64JAIRbGjYC92MggJdmTxLLV2QUjuypIP";

        public static async Task<List<string>> GetTrendingStockMarketTopics()
        {
            try
            {
                var userClient = new TwitterClient(TwitterApiKey, TwitterApiSecret, TwitterAccessToken, TwitterAccessSecret);
                var authenticatedUser = await userClient.Users.GetAuthenticatedUserAsync();
                var rateLimits = await userClient.RateLimits.GetRateLimitsAsync();
                Console.WriteLine(rateLimits);
                Console.WriteLine($"Authenticated as: {authenticatedUser}");
                // Authenticate with Twitter API
                //var userClient = new TwitterClient(TwitterApiKey, TwitterApiSecret, TwitterAccessToken, TwitterAccessSecret);

                // Get trending topics for India (WOEID: 23424848)

                // With this corrected line:
                var trends = await userClient.Trends.GetPlaceTrendsAtAsync(23424848);

                // Filter topics related to the stock market
                var stockMarketKeywords = new[] { "stock", "market", "shares", "Nifty", "Sensex", "IPO", "investment" };
                var relevantTrends = trends.Trends
                    .Where(trend => stockMarketKeywords.Any(keyword => trend.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0))
                    .Select(trend => trend.Name)
                    .ToList();

                // Perform sentiment analysis on the trends
                var impactfulTrends = new List<string>();
                foreach (var trend in relevantTrends)
                {
                    var sentiment = await AnalyzeSentiment(trend);
                    if (sentiment == "positive" || sentiment == "negative") // Filter impactful trends
                    {
                        impactfulTrends.Add(trend);
                    }
                }

                return impactfulTrends;
            }
            catch (Exception ex)          
            {
                Console.WriteLine($"Error fetching trending topics: {ex.Message}");
                return new List<string>();
            }
        }

        private static async Task<string> AnalyzeSentiment(string text)
        {
            // Placeholder for sentiment analysis logic
            // You can integrate a sentiment analysis API like Google Natural Language API or Azure Text Analytics
            await Task.Delay(100); // Simulate API call
            return "positive"; // Example response
        }
    }
}
