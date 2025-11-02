using ConsoleApp2.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Article_Analyzer
{
    public static class ArticleAnalyzer
    {
        // --- Layer 1: Thematic Keywords ---
        private static readonly Dictionary<string, string[]> ThematicKeywords = new Dictionary<string, string[]>
        {
            ["Economic"] = new[] { "gdp", "inflation", "interest rate", "repo rate", "monetary policy", "fiscal deficit", "cpi", "iip" },
            ["Corporate"] = new[] { "earnings", "profit", "loss", "merger", "acquisition", "ceo", "cto", "board meeting", "dividend", "buyback", "quarterly results" },
            ["Government & Policy"] = new[] { "government", "policy", "trade agreement", "fta", "budget", "tax", "regulation", "ministry of finance", "parliament" },
            ["Sector-Specific"] = new[] { "telecom", "banking", "auto sector", "pharma", "real estate", "it sector" }
        };

        // --- Layer 2: High-Impact Keywords and Entities ---
        private static readonly string[] HighImpactKeywords = { "stock market", "sensex", "nifty", "bse", "nse", "ipo", "fpo", "bullish", "bearish", "market crash", "rally" };
        private static readonly string[] HighImpactEntities = { "rbi", "reserve bank of india", "sebi", "securities and exchange board of india" };

        // --- Layer 3: Sentiment Analysis Dictionaries ---
        private static readonly string[] PositiveWords = { "growth", "profit", "rise", "surge", "optimistic", "stable", "upbeat", "historic", "beating expectations", "strong" };
        private static readonly string[] NegativeWords = { "loss", "decline", "fall", "volatile", "concerns", "slump", "downturn", "crash", "fear", "weak" };

        private const double ImportanceThreshold = 30.0; // Score needed to be considered important

        /// <summary>
        /// Analyzes a news article to determine its importance to the Indian share market.
        /// </summary>
        public static AnalysisResult Analyze(NewsArticle article)
        {
            var result = new AnalysisResult();
            string combinedText = $"{article.Title.ToLower()} {article.Content.ToLower()}";

            double totalScore = 0;

            // 1. Thematic Analysis
            var (theme, themeScore) = PerformThematicAnalysis(combinedText, result);
            result.PrimaryTheme = theme;
            totalScore += themeScore;

            // 2. Keyword and Entity Recognition
            var keywordScore = PerformKeywordAndEntityAnalysis(combinedText, result);
            totalScore += keywordScore;

            // 3. Sentiment Analysis
            var (sentimentLabel, sentimentScore) = PerformSentimentAnalysis(combinedText);
            result.SentimentLabel = sentimentLabel;
            result.SentimentScore = sentimentScore;

            // Sentiment modifies the score: positive news is more impactful, negative news even more so.
            if (sentimentLabel == "Positive") totalScore *= 1.1;
            if (sentimentLabel == "Negative") totalScore *= 1.3; // Negative news often has a stronger, faster impact.

            result.ImportanceScore = Math.Min(totalScore, 100.0); // Cap score at 100
            result.IsImportant = result.ImportanceScore >= ImportanceThreshold;

            return result;
        }

        private static (string, double) PerformThematicAnalysis(string text, AnalysisResult result)
        {
            double maxScore = 0;
            string bestTheme = "General/Unclassified";

            foreach (var theme in ThematicKeywords)
            {
                double currentScore = 0;
                foreach (var keyword in theme.Value)
                {
                    if (text.Contains(keyword))
                    {
                        currentScore += 20; // High score for matching a theme keyword
                        result.FoundKeywords.Add(keyword);
                    }
                }
                if (currentScore > maxScore)
                {
                    maxScore = currentScore;
                    bestTheme = theme.Key;
                }
            }
            return (bestTheme, maxScore);
        }

        private static double PerformKeywordAndEntityAnalysis(string text, AnalysisResult result)
        {
            double score = 0;

            foreach (var keyword in HighImpactKeywords)
            {
                if (text.Contains(keyword))
                {
                    score += 25; // High weight for direct market terms
                    if (!result.FoundKeywords.Contains(keyword)) result.FoundKeywords.Add(keyword);
                }
            }

            foreach (var entity in HighImpactEntities)
            {
                if (text.Contains(entity))
                {
                    score += 40; // Highest weight for key market regulators
                    result.FoundEntities.Add(entity);
                }
            }

            return score;
        }

        private static (string, double) PerformSentimentAnalysis(string text)
        {
            int positiveCount = PositiveWords.Count(word => text.Contains(word));
            int negativeCount = NegativeWords.Count(word => text.Contains(word));

            double score = positiveCount - negativeCount;
            string label = "Neutral";

            if (score > 0) label = "Positive";
            else if (score < 0) label = "Negative";

            return (label, score);
        }
    }
}
