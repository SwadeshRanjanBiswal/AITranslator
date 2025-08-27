using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public static class CaptionGenerator
    {
        public class SubtitleEntry
        {
            public int Index { get; set; }
            public TimeSpan StartTime { get; set; }
            public TimeSpan EndTime { get; set; }
            public string Text { get; set; }
        }

        public class SrtGenerator
        {
            public void GenerateSrtFile(List<SubtitleEntry> subtitles, string outputPath)
            {
                var srtContent = new StringBuilder();

                foreach (var subtitle in subtitles)
                {
                    srtContent.AppendLine(subtitle.Index.ToString());
                    srtContent.AppendLine($"{FormatTime(subtitle.StartTime)} --> {FormatTime(subtitle.EndTime)}");
                    srtContent.AppendLine(subtitle.Text);
                    srtContent.AppendLine();
                }

                File.WriteAllText(outputPath, srtContent.ToString());
            }

            private string FormatTime(TimeSpan time)
            {
                return $"{time:hh\\:mm\\:ss\\,fff}";
            }
        }
    }
}
