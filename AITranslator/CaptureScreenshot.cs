using PuppeteerSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public static class CaptureScreenshot
    {
        public static async Task CaptureScreenshotAsync(string url, string outputPath)
        {
            await new BrowserFetcher().DownloadAsync();
            using (var browser = await Puppeteer.LaunchAsync(new LaunchOptions { Headless = true }))
            {
                using (var page = await browser.NewPageAsync())
                {
                    await page.GoToAsync(url);
                    await page.ScreenshotAsync(outputPath);
                }
            }
        }
    }
}
