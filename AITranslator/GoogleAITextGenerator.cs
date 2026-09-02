using Google.Apis.Auth.OAuth2;
using Google.Cloud.AIPlatform.V1;
using Grpc.Auth;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Content = Google.Cloud.AIPlatform.V1.Content;

namespace ConsoleApp2
{
    public static class GoogleAITextGenerator
    {
        //private static string _apiKey = "AIzaSyAcd5SHbUCPAnrHhWdzQhgRC7Ucr-DGu0A";
        private static string _apiKey = "AIzaSyAHd08Nmkzl58adJUL2yZzl2aa6Qkyv6Ds";
        private static readonly string _baseUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-3-flash-preview:generateContent"; // Or other model

        public static async Task<string> CreateContentWithGeminiAI(string prompt)
        {
            try
            {
                var requestBody = new
                {
                    contents = new[] {
                    new {
                        role = "user",
                        parts = new [] {
                            new {
                                text = prompt
                            }
                        }
                    }
                },
                    generationConfig = new
                    {
                        temperature = 0.9,
                        topK = 50,
                        topP = 0.95,
                        maxOutputTokens = 4096,
                        stopSequences = new string[] { }
                    },
                    safetySettings = new string[] { }
                };

                var jsonBody = JsonConvert.SerializeObject(requestBody);

                using (var client = new HttpClient())
                {
                    var request = new HttpRequestMessage(HttpMethod.Post, _baseUrl + "?key=" + _apiKey);
                    request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                    var response = await client.SendAsync(request);

                    if (response.IsSuccessStatusCode)
                    {
                        var responseBody = await response.Content.ReadAsStringAsync();
                        var parsedResponse = JsonConvert.DeserializeObject<dynamic>(responseBody);
                        var generatedText = parsedResponse?.candidates[0]?.content?.parts[0]?.text;

                        return generatedText;
                    }
                    else
                    {
                        throw new Exception($"API Error: {response.StatusCode} - {response.ReasonPhrase}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Oops! Something went wrong: {ex.Message}");
                return null;
            }
        }

        public static async Task<string> AnalyzeHashtagsWithGeminiAI(string geminiOutput, List<string> trendingHashTags)
        {
            // Extract hashtags from Gemini output using regex
            var hashtagMatches = Regex.Matches(geminiOutput ?? "", @"#\w+");
            var outputHashtags = new List<string>();
            foreach (Match match in hashtagMatches)
            {
                outputHashtags.Add(match.Value.ToLower());
            }

            List<string> trendHashtags = trendingHashTags;

            var prompt = new StringBuilder();
            prompt.AppendLine("Analyze detail of the news and the following hashtags with more accuracy from the generated content and compare them with trending hashtags and news more significantly and relevantly .");
            prompt.AppendLine("Generated Content Hashtags: " + string.Join(", ", outputHashtags));
            prompt.AppendLine("Trending Hashtags: " + string.Join(", ", trendHashtags));
            prompt.AppendLine("Which generated hashtags are trending? Which are not? Provide a brief analysis with acuuracy and compare with recent Indian share market news and its impact on Indian share market.");
            prompt.AppendLine("Return Important id the analysis matches with the hashtags otherwise return Non Important");

            // Await the async call
            var analysis = await CreateContentWithGeminiAI(prompt.ToString());
            analysis = ExtractReturnValue(analysis);
            return analysis;
        }
        public static string ExtractReturnValue(string analysisText)
        {
            if (string.IsNullOrEmpty(analysisText))
                return null;

            // Look for "Important" or "Non Important" as whole words, case-insensitive
            var match = Regex.Match(analysisText, @"\b(Important|Non Important)\b", RegexOptions.IgnoreCase);
            if (match.Success)
                return match.Value.Trim();

            return "Not Important";
        }
    }

}
