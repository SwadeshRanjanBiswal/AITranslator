using System.Text.RegularExpressions;

namespace ConsoleApp2
{
    public static class PathSanitizer
    {
        public static string SanitizeDirectoryPath(string path)
        {
            // Decode HTML entities first
            return Regex.Replace(path, "[^0-9A-Za-z]+", "_");
        }
        public static string SanitizeFilePath(string path)
        {
            // Decode HTML entities first
            return Regex.Replace(path, "[^0-9A-Za-z]+", "_");
        }
    }
}
