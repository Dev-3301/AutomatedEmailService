using AES.Enums;
using AES.Models;

namespace AES.Interfaces
{
    public interface IEmailService
    {
        void QueueEmails();
        // void HandleFailedEmails(EmailJob job);
        void SendEmail();
        // void LogResults(EmailJob job, Status status);
    }
}