using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using HtmlAgilityPack;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace ConsoleApp2
{
    public static class GoogleTrendsFetcher
    {
        public static async Task GetTrendingTopicsAsync()
        {
            string url = "https://trends.google.com/trending?geo=IN&hours=168&category=10";
            string html = await FetchPageAsync(url);
            List<string> trends = ParseTrendingTopics(html);
            SaveTrendsToJson(trends, "trends.json");
            Console.WriteLine($"Saved {trends.Count} trends to trends.json");
        }
        static async Task<string> FetchPageAsync(string url)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");
            HttpResponseMessage response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        // Parse the HTML to extract trend titles from the first column of the table:contentReference[oaicite:7]{index=7}
        static List<string> ParseTrendingTopics(string html)
        {
            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var titles = new List<string>();
            // Select the first <td> in each <tr> of the table (the "Trends" column)
            var cells = doc.DocumentNode.SelectNodes("//table//tr/td[1]");
            if (cells != null)
            {
                foreach (var cell in cells)
                {
                    string text = cell.InnerText.Trim();
                    if (!string.IsNullOrEmpty(text) &&
                        !text.Equals("Trends", StringComparison.OrdinalIgnoreCase))
                    {
                        titles.Add(text);
                    }
                }
            }
            return titles;
        }

        // Serialize the list of trends to JSON and save to a file:contentReference[oaicite:8]{index=8}:contentReference[oaicite:9]{index=9}
        static void SaveTrendsToJson(List<string> trends, string filePath)
        {
            string json = JsonSerializer.Serialize(trends);
            File.WriteAllText(filePath, json);
        }
        private static bool WaitForFile(string directoryPath, TimeSpan timeout)
        {
            var initialFiles = Directory.GetFiles(directoryPath);
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            while (stopwatch.Elapsed < timeout)
            {
                var currentFiles = Directory.GetFiles(directoryPath);
                var newFiles = currentFiles.Except(initialFiles).Where(file => file.EndsWith(".csv")).ToList();

                if (newFiles.Any())
                {
                    Console.WriteLine($"New file detected: {newFiles.First()}");
                    return true;
                }

                Thread.Sleep(500); // Check every 500ms
            }

            return false;
        }
    }
}
