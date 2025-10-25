using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using AES.Services;

using MailKit.Net.Smtp;
using MailKit;
using MimeKit;

using AES.Interfaces;
using AES.Enums;
using AES.Models;



namespace AES.Services
{
    public class EmailService : IEmailService
    {
        private Queue<EmailJob> emailQueue;
        private readonly ILogger _logger;
        private DateTime today;
        private readonly string _filename;

        public EmailService(ILogger Logger, string filename = "email_reminders.json")
        {
            emailQueue = new Queue<EmailJob>();
            _filename = filename;
            _logger = Logger;
            today = DateTime.Today.Date;
        }

        public void QueueEmails()
        {

            if(!File.Exists(_filename)){
                _logger.LogError($"File not found: {_filename}");
            }

            List<EmailJob> emailJob = new List<EmailJob>();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter(null) }
            };

            using (StreamReader r = new StreamReader(_filename))
            {
                string json = r.ReadToEnd();
                emailJob = JsonSerializer.Deserialize<List<EmailJob>>(json, options)
                            ?? new List<EmailJob>();
            }

            foreach (EmailJob job in emailJob)
            {
                if (job.ScheduledDate.Date == today.Date)
                {
                    emailQueue.Enqueue(job);
                }
            }
        }

        public void SendEmail(){
            if(emailQueue.Count == 0){
                _logger.LogInfo("No emails to send today");
                return;
            }

            try{
                using(var smtp = new SmtpClient()){
                    smtp.Connect("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);

                    var emailUser = Environment.GetEnvironmentVariable("EMAIL_USER");
                    var emailPass = Environment.GetEnvironmentVariable("EMAIL_PASS");

                    smtp.Authenticate(emailUser, emailPass);

                    while(emailQueue.Count > 0){
                        var job = emailQueue.Dequeue();

                        var email = new MimeMessage();
                        email.From.Add(new MailboxAddress("Taskly", emailUser));
                        email.To.Add(new MailboxAddress("", job.Recepient));
                        email.Subject = job.Subject;
                        email.Body = new TextPart("plain") {Text = job.Body};

                        try{
                            smtp.Send(email);
                            _logger.LogInfo($"Email sent to {job.Recepient}.");

                        }catch(Exception ex){
                            _logger.LogError($"Failed to send email to {job.Recepient}", ex);
                        }
                    }
                }

            }catch(Exception ex ){
                _logger.LogError("SMTP connection failed", ex);
            }
        }
    }
}
