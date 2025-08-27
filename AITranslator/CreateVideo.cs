using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xabe.FFmpeg;

namespace ConsoleApp2
{
    public static class CreateVideo
    {
        public static async Task CreateVideoAsync(string imagePath, string audioPath, string outputVideoPath)
        {
            var mediaInfo = await FFmpeg.GetMediaInfo(audioPath);
            var audioDuration = mediaInfo.Duration;

            var conversion = FFmpeg.Conversions.New()
                .AddParameter($"-loop 1 -i \"{imagePath}\"")
                .AddParameter($"-i \"{audioPath}\"")
                .SetOutput(outputVideoPath)
                .AddParameter($"-c:v libx264 -tune stillimage -c:a aac -b:a 192k -pix_fmt yuv420p -t {audioDuration.TotalSeconds}");

            await conversion.Start();
        }
    }
}
