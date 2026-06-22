using System;

namespace CybersecurityChatbotWPF.Models
{
    public class ActivityLogEntry
    {
        public int Id { get; set; }
        public string Action { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public string Category { get; set; } = string.Empty;

        public string DisplayText => $"[{Timestamp:HH:mm:ss}] {Action}: {Description}";
    }
}