using System;
using System.IO;

using AES.Interfaces;

namespace AES.Services
{
    public class LoggerService: ILogger
    {
        private readonly string _filepath;

        public LoggerService(string filepath = "logs.txt"){
            _filepath = filepath;
        }

        public void LogInfo(string message){
            WriteLog("Info", message);
        }

        public void LogError(string message, Exception? ex = null){
            string fullmessage = ex == null
                ? message
                :$"{message}. Exception: {ex.Message}\n StackTrace: {ex.StackTrace}";

            WriteLog("Error", fullmessage);
        }

        private void WriteLog(string level, string message){
            using(var writer = File.AppendText(_filepath))
            {
                writer.WriteLine($"[{DateTime.Now:yyyy-mm-dd HH-mm-ss}] [{level}] [{message}]");
            }
        }
    }
}