namespace OrdersBGService.Models
{
    public class EmailQueue
    {
        public int Id { get; set; }
        public string ToEmail { get; set; } = default!;
        public string Subject { get; set; } = default!;
        public string Body { get; set; } = default!;
        public bool IsSent { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? SentAt { get; set; }
        public int Attempts { get; set; }
        public string? LastError { get; set; }
    }
}
