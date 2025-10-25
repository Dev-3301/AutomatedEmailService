using System;
using AES.Interfaces;

namespace AES.App
{
    public class AppRunner
    {
        private readonly IEmailService _emailService;

        public AppRunner(IEmailService emailService){
            _emailService = emailService;
        }

        public void Run(){
            Console.WriteLine("Starting Automated Email Service");
            _emailService.QueueEmails();
            _emailService.SendEmail();
            Console.WriteLine("Ending Automated Email Service.");
        }
    }
}
