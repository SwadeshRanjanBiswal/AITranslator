using HtmlAgilityPack;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.IO;

namespace ConsoleApp2
{
    public static class GoogleTrendsScraper
    {
        private static readonly string GoogleTrendsUrl = "https://trends.google.com/trending?geo=IN&hours=168&category=10";

        public static async Task FetchTrendsColumnDataAsync(string url, string fileName)
        {
            // Configure ChromeDriver to run in headless mode
            var options = new ChromeOptions();
            options.AddArgument("--headless");      // Run in headless mode (no UI)
            options.AddArgument("--disable-gpu");   // Disable GPU usage (optional, some systems)

            // Initialize the ChromeDriver (ensure chromedriver executable is available)
            var driver = new ChromeDriver(options);

            driver.Navigate().GoToUrl(url);

            // Wait until the trends table is present on the page (explicit wait)
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));
            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("trend-table")));

            // Locate the trends table and its rows
            var trendsTable = driver.FindElement(By.Id("trend-table"));
            var tbody = trendsTable.FindElements(By.TagName("tbody"))[1];
            var rows = tbody.FindElements(By.TagName("tr"));

            var trendTitles = new List<string>();
            foreach (var row in rows)
            {
                // Each row should have cells; the second cell (index 1) contains the trend title
                var cells = row.FindElements(By.TagName("td"));
                if (cells.Count >= 2)
                {
                    string title = cells[1].Text.Trim();
                    if (!string.IsNullOrEmpty(title))
                    {
                        trendTitles.Add(title);
                    }
                }
            }

            // Serialize the list of trend titles to JSON and save to file
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(trendTitles, jsonOptions);
            File.WriteAllText(fileName, jsonString);

            // Clean up and close the browser
            driver.Quit();
        }
    }
}

