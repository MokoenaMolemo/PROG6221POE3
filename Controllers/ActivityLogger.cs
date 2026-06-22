using System;
using System.Collections.Generic;
using System.Linq;
using CybersecurityChatbotWPF.Models;

namespace CybersecurityChatbotWPF.Controllers
{
    public class ActivityLogger
    {
        private List<ActivityLogEntry> _logEntries;
        private readonly int _maxEntries = 20;

        public ActivityLogger()
        {
            _logEntries = new List<ActivityLogEntry>();
        }

        public void LogAction(string action, string description, string category = "General")
        {
            var entry = new ActivityLogEntry
            {
                Id = _logEntries.Count + 1,
                Action = action,
                Description = description,
                Timestamp = DateTime.Now,
                Category = category
            };

            _logEntries.Add(entry);

            
            if (_logEntries.Count > _maxEntries)
            {
                _logEntries = _logEntries.Skip(_logEntries.Count - _maxEntries).ToList();
            }

            System.Diagnostics.Debug.WriteLine($"Log: {entry.DisplayText}");
        }

        public List<ActivityLogEntry> GetRecentLogs(int count = 10)
        {
            return _logEntries.OrderByDescending(e => e.Timestamp).Take(count).ToList();
        }

        public List<ActivityLogEntry> GetLogsByCategory(string category)
        {
            return _logEntries.Where(e => e.Category == category).OrderByDescending(e => e.Timestamp).ToList();
        }

        public string GetLogSummary(int count = 10)
        {
            var logs = GetRecentLogs(count);
            if (!logs.Any())
                return "No recent activities. Start interacting with the chatbot to log actions!";

            var summary = " Here's a summary of recent actions:\n\n";
            for (int i = 0; i < logs.Count; i++)
            {
                summary += $"{i + 1}. {logs[i].DisplayText}\n";
            }
            return summary;
        }

        public void ClearLogs()
        {
            _logEntries.Clear();
        }
    }
}