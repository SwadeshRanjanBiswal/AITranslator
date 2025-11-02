using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Article_Analyzer
{
    public class AnalysisResult
    {
        public bool IsImportant { get; set; }
        public double ImportanceScore { get; set; }
        public string PrimaryTheme { get; set; } = "N/A";
        public double SentimentScore { get; set; }
        public string SentimentLabel { get; set; } = "Neutral";
        public List<string> FoundKeywords { get; set; } = new List<string>();
        public List<string> FoundEntities { get; set; } = new List<string>();

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine("------------------------------------------------------");
            sb.AppendLine($"** Analysis Result: {(IsImportant ? "IMPORTANT" : "NOT IMPORTANT")} **");
            sb.AppendLine($"Importance Score: {ImportanceScore:F2} / 100.00");
            sb.AppendLine($"Primary Theme: {PrimaryTheme}");
            sb.AppendLine($"Sentiment: {SentimentLabel} (Score: {SentimentScore})");
            if (FoundKeywords.Count > 0)
            {
                sb.AppendLine($"Found Keywords: {string.Join(", ", FoundKeywords)}");
            }
            if (FoundEntities.Count > 0)
            {
                sb.AppendLine($"Found Entities: {string.Join(", ", FoundEntities)}");
            }
            sb.AppendLine("------------------------------------------------------");
            return sb.ToString();
        }
    }
}
