using AES.Enums;

namespace AES.Models
{
    public class EmailJob
    {
        public string? Recepient{ get; set;}
        public string? Subject{ get; set; }
        public string? Body{ get; set; }
        public DateTime ScheduledDate{ get; set; }
        public Status status{ get; set; }

    }
}