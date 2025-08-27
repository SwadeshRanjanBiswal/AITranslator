using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xabe.FFmpeg;

namespace ConsoleApp2
{
    public static class AddSubtitles
    {
        public static async Task AddSubtitlesAsync(string inputVideoPath, string subtitlePath, string outputVideoPath)
        {
            var conversion = FFmpeg.Conversions.New()
                .AddParameter($"-i \"{inputVideoPath}\"")
                .AddParameter($"-vf subtitles=\"{subtitlePath}\"")
                .SetOutput(outputVideoPath);

            await conversion.Start();
        }
    }
}
