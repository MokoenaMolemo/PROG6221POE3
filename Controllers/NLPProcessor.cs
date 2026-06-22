using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace CybersecurityChatbotWPF.Controllers
{
    public class NLPProcessor
    {
        private Dictionary<string, List<string>> _intentPatterns;

        public NLPProcessor()
        {
            InitializeIntentPatterns();
        }

        private void InitializeIntentPatterns()
        {
            _intentPatterns = new Dictionary<string, List<string>>
            {
                ["add_task"] = new List<string>
                {
                    @"add\s*(?:a)?\s*task",
                    @"new task",
                    @"create task",
                    @"add.*task",
                    @"task.*add"
                },
                ["add_reminder"] = new List<string>
                {
                    @"remind(?:er)? me",
                    @"set a reminder",
                    @"remind me to",
                    @"remind.*about",
                    @"set reminder"
                },
                ["show_tasks"] = new List<string>
                {
                    @"show tasks",
                    @"list tasks",
                    @"view tasks",
                    @"my tasks",
                    @"what tasks"
                },
                ["complete_task"] = new List<string>
                {
                    @"complete task",
                    @"mark complete",
                    @"task done",
                    @"finish task",
                    @"done"
                },
                ["delete_task"] = new List<string>
                {
                    @"delete task",
                    @"remove task",
                    @"clear task",
                    @"delete.*task"
                },
                ["start_quiz"] = new List<string>
                {
                    @"start quiz",
                    @"quiz",
                    @"take quiz",
                    @"test me",
                    @"cybersecurity quiz"
                },
                ["show_log"] = new List<string>
                {
                    @"show log",
                    @"activity log",
                    @"what have you done",
                    @"show activity",
                    @"recent actions",
                    @"what did you do"
                },
                ["help"] = new List<string>
                {
                    @"help",
                    @"what can you do",
                    @"commands",
                    @"how to"
                }
            };
        }

        public string DetectIntent(string userInput)
        {
            string lowerInput = userInput.ToLower();

            foreach (var intent in _intentPatterns)
            {
                foreach (var pattern in intent.Value)
                {
                    if (Regex.IsMatch(lowerInput, pattern, RegexOptions.IgnoreCase))
                    {
                        return intent.Key;
                    }
                }
            }

            return "unknown";
        }

        public (string taskTitle, string reminderDate) ExtractTaskInfo(string userInput)
        {
            string taskTitle = string.Empty;
            string reminderDate = string.Empty;

            // Extract task title
            var taskPatterns = new[]
            {
                @"(?:add|create|new)\s*(?:a\s*)?task\s*(?:to\s*)?(?:for\s*)?(.*?)(?:\s+with\s+reminder|\s+on\s+|$)",
                @"task\s*(?:to\s*)?(.*?)(?:\s+reminder|\s+on\s+|$)"
            };

            foreach (var pattern in taskPatterns)
            {
                var match = Regex.Match(userInput, pattern, RegexOptions.IgnoreCase);
                if (match.Success && !string.IsNullOrEmpty(match.Groups[1].Value))
                {
                    taskTitle = match.Groups[1].Value.Trim();
                    break;
                }
            }

            // Extract reminder date
            var datePatterns = new[]
            {
                @"(?:remind\s*me\s*in\s*)(\d+)\s*(day|days|week|weeks|month|months)",
                @"(?:on\s*)(\d{4}-\d{2}-\d{2})",
                @"(?:tomorrow|today|next\s*week|next\s*month)"
            };

            foreach (var pattern in datePatterns)
            {
                var match = Regex.Match(userInput, pattern, RegexOptions.IgnoreCase);
                if (match.Success)
                {
                    if (match.Groups.Count > 1)
                    {
                        int amount = int.Parse(match.Groups[1].Value);
                        string unit = match.Groups[2].Value.ToLower();
                        var reminderDateObj = DateTime.Now;

                        if (unit.Contains("day"))
                            reminderDateObj = reminderDateObj.AddDays(amount);
                        else if (unit.Contains("week"))
                            reminderDateObj = reminderDateObj.AddDays(amount * 7);
                        else if (unit.Contains("month"))
                            reminderDateObj = reminderDateObj.AddMonths(amount);

                        reminderDate = reminderDateObj.ToString("yyyy-MM-dd HH:mm");
                    }
                    break;
                }
            }

            return (taskTitle, reminderDate);
        }

        public string ExtractReminderInfo(string userInput)
        {
            // Extract reminder text
            var match = Regex.Match(userInput, @"remind\s*me\s*(?:to\s*)?(.*?)(?:\s+in\s+|\s+on\s+|$)", RegexOptions.IgnoreCase);
            if (match.Success && !string.IsNullOrEmpty(match.Groups[1].Value))
            {
                return match.Groups[1].Value.Trim();
            }

            return string.Empty;
        }
    }
}