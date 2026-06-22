using System;

namespace CybersecurityChatbotWPF.Models
{
    public class Task
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime? ReminderDate { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }

        public string Status => IsCompleted ? "✅ Completed" : "⏳ Pending";
        public string ReminderDisplay => ReminderDate.HasValue ? ReminderDate.Value.ToString("yyyy-MM-dd HH:mm") : "No reminder";
    }
}