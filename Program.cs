using DotNetEnv;

using AES.Services;
using AES.App;
using AES.Interfaces;


namespace AES
{
    class Program
    {
        static void Main(string[] args)
        {
            Env.Load();

            var logger = new LoggerService();
            var service = new EmailService(logger);
            var app = new AppRunner(service);
            app.Run();
        }
    }
}