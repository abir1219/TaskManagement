using System;

namespace TaskManagement.Services
{
    public class Logger
    {
        public readonly string _path;

        public Logger(string path = "log.txt")
        {
            _path = path;
        }

        public async Task LogAsync(string message)
        {
            try
            {
                var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message} {Environment.NewLine}";
            } catch
            {
                Console.WriteLine("Logging Failed");
            }
        }
    } 
}