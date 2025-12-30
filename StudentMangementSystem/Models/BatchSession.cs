namespace StudentMangementSystem.Models
{
    public class BatchSession
    {
        public int SessionId { get; set; }
        public int BatchId { get; set; }

        public string TopicName { get; set; }
        public string TopicDescription { get; set; }
        public string YoutubeVideoId { get; set; }

        public int DurationInMinutes { get; set; }
        public DateTime SessionDate { get; set; }

        public int DisplayOrder { get; set; }

        // Timestamp fields
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
