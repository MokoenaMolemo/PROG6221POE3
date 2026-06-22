using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CybersecurityChatbotWPF.Models;
using TaskModel = CybersecurityChatbotWPF.Models.Task;

namespace CybersecurityChatbotWPF.Controllers
{
    public class ChatbotController
    {
        // Existing fields
        private ResponseManager _responseManager;
        private KeywordRecognizer _keywordRecognizer;
        private SentimentAnalyzer _sentimentAnalyzer;
        private MemoryManager _memoryManager;
        private ConversationContext _context;

        // NEW Part 3 fields
        private TaskManager _taskManager;
        private QuizManager _quizManager;
        private ActivityLogger _logger;
        private NLPProcessor _nlpProcessor;

        public ChatbotController()
        {
            // Existing initializations
            _responseManager = new ResponseManager();
            _keywordRecognizer = new KeywordRecognizer();
            _sentimentAnalyzer = new SentimentAnalyzer();
            _memoryManager = new MemoryManager();
            _context = new ConversationContext();

            // NEW Part 3 initializations
            _logger = new ActivityLogger();
            _taskManager = new TaskManager(_logger);
            _quizManager = new QuizManager(_logger);
            _nlpProcessor = new NLPProcessor();
        }

        // FIXED: Using fully qualified name for System.Threading.Tasks.Task
        public async System.Threading.Tasks.Task<string> ProcessUserInputAsync(string userInput)
        {
            await System.Threading.Tasks.Task.Delay(300);

            if (string.IsNullOrWhiteSpace(userInput))
                return "Please type a message. I'm here to help with cybersecurity! ";

            // Log user input
            _logger.LogAction("User Input", userInput, "Interaction");

            // Extract name
            if (userInput.ToLower().Contains("my name is") || userInput.ToLower().Contains("i'm ") || userInput.ToLower().Contains("i am "))
            {
                ExtractName(userInput);
            }

            // Extract topic preference
            if (userInput.ToLower().Contains("interested in") || userInput.ToLower().Contains("like to learn about"))
            {
                ExtractTopicPreference(userInput);
            }

            // Detect intent using NLP
            string intent = _nlpProcessor.DetectIntent(userInput);

            // Handle intents
            if (intent != "unknown")
            {
                switch (intent)
                {
                    case "add_task":
                        return await HandleAddTask(userInput);

                    case "add_reminder":
                        return await HandleAddReminder(userInput);

                    case "show_tasks":
                        return await HandleShowTasks(userInput);

                    case "complete_task":
                        return await HandleCompleteTask(userInput);

                    case "delete_task":
                        return await HandleDeleteTask(userInput);

                    case "start_quiz":
                        return _quizManager.StartQuiz();

                    case "show_log":
                        return _logger.GetLogSummary(10);

                    case "help":
                        return GetHelpResponse();
                }
            }

            // Handle quiz answers
            if (_quizManager.IsQuizActive)
            {
                string result = _quizManager.SubmitAnswer(userInput);
                _logger.LogAction("Quiz Answer", userInput, "Quiz");
                return result;
            }

            string sentiment = _sentimentAnalyzer.AnalyzeSentiment(userInput);
            string topic = _keywordRecognizer.RecognizeTopic(userInput);

            // Handle follow-up
            if (_context.IsFollowUpRequest(userInput) && !string.IsNullOrEmpty(_context.CurrentTopic))
            {
                _context.FollowUpCount++;
                string followUpResponse = _responseManager.GetRandomTip(_context.CurrentTopic);
                string sentimentResponse = _sentimentAnalyzer.GetSentimentResponse(sentiment, _context.CurrentTopic);

                _logger.LogAction("Follow-up", $"Continued topic: {_context.CurrentTopic}", "Conversation");

                if (!string.IsNullOrEmpty(sentimentResponse))
                    return $"{sentimentResponse}\n\n{followUpResponse}\n\n{_responseManager.GetFollowUpResponse(_context.CurrentTopic)}";

                return $"{followUpResponse}\n\n{_responseManager.GetFollowUpResponse(_context.CurrentTopic)}";
            }

            // Recognizes the topic
            if (!string.IsNullOrEmpty(topic))
            {
                _context.SetTopic(topic);
                _memoryManager.AddDiscussedTopic(topic);

                string sentimentResponse = _sentimentAnalyzer.GetSentimentResponse(sentiment, topic);
                string detailedResponse = _responseManager.GetDetailedResponse(topic);
                string randomTip = _responseManager.GetRandomTip(topic);

                string finalResponse = string.IsNullOrEmpty(detailedResponse) ? randomTip : detailedResponse;

                if (!string.IsNullOrEmpty(sentimentResponse))
                    finalResponse = $"{sentimentResponse}\n\n{finalResponse}";

                finalResponse = _memoryManager.GetPersonalizedResponse(finalResponse);
                _context.LastBotResponse = finalResponse;

                _logger.LogAction("Topic Response", $"Responded to topic: {topic}", "Education");
                return finalResponse;
            }

            // Handles any special commands
            if (IsGreeting(userInput))
                return GetGreetingResponse();

            if (IsFarewell(userInput))
                return GetFarewellResponse();

            if (userInput.ToLower().Contains("help"))
                return GetHelpResponse();

            if (userInput.ToLower().Contains("summary") || userInput.ToLower().Contains("session"))
                return GetSessionSummary();

            // Log unknown input
            _logger.LogAction("Unknown Input", "User input not recognized", "Error");
            return _responseManager.GetDefaultResponse();
        }

        // NEW Part 3: Task Handlers
        // FIXED: Using fully qualified name for System.Threading.Tasks.Task
        private async System.Threading.Tasks.Task<string> HandleAddTask(string userInput)
        {
            var (taskTitle, reminderDate) = _nlpProcessor.ExtractTaskInfo(userInput);

            if (string.IsNullOrEmpty(taskTitle))
                return "What task would you like to add? Example: 'Add task to enable two-factor authentication'";

            string result = _taskManager.AddTask(taskTitle, "", reminderDate);
            _logger.LogAction("Task Added", taskTitle, "Task");
            return result;
        }

        // FIXED: Using fully qualified name for System.Threading.Tasks.Task
        private async System.Threading.Tasks.Task<string> HandleAddReminder(string userInput)
        {
            string reminderText = _nlpProcessor.ExtractReminderInfo(userInput);

            if (string.IsNullOrEmpty(reminderText))
                return "What would you like me to remind you about?";

            _logger.LogAction("Reminder Set", reminderText, "Reminder");
            return $" Reminder set for: '{reminderText}' on {DateTime.Now.AddDays(1):yyyy-MM-dd HH:mm}\n\nWould you like to add this as a task as well?";
        }

        // FIXED: Using fully qualified name for System.Threading.Tasks.Task
        private async System.Threading.Tasks.Task<string> HandleShowTasks(string userInput)
        {
            return _taskManager.ListTasks();
        }

        // FIXED: Using fully qualified name for System.Threading.Tasks.Task
        private async System.Threading.Tasks.Task<string> HandleCompleteTask(string userInput)
        {
            // Extract task identifier
            string taskId = userInput.Replace("complete task", "").Replace("mark complete", "").Trim();
            if (string.IsNullOrEmpty(taskId))
                return "Which task would you like to complete? Please specify the task title or ID.";

            return _taskManager.CompleteTask(taskId);
        }

        // FIXED: Using fully qualified name for System.Threading.Tasks.Task
        private async System.Threading.Tasks.Task<string> HandleDeleteTask(string userInput)
        {
            string taskId = userInput.Replace("delete task", "").Replace("remove task", "").Trim();
            if (string.IsNullOrEmpty(taskId))
                return "Which task would you like to delete? Please specify the task title or ID.";

            return _taskManager.DeleteTask(taskId);
        }

        private void ExtractName(string userInput)
        {
            string[] patterns = { "my name is ", "i'm ", "i am ", "call me " };
            string lowerInput = userInput.ToLower();

            foreach (string pattern in patterns)
            {
                if (lowerInput.Contains(pattern))
                {
                    int index = lowerInput.IndexOf(pattern) + pattern.Length;
                    if (index < userInput.Length)
                    {
                        string name = userInput.Substring(index).Trim().Split(' ')[0];
                        if (!string.IsNullOrEmpty(name) && name.Length > 1)
                        {
                            _memoryManager.RememberUserInfo("name", name);
                            _logger.LogAction("Name Learned", $"User name: {name}", "Memory");
                        }
                    }
                    break;
                }
            }
        }

        private void ExtractTopicPreference(string userInput)
        {
            List<string> topics = _keywordRecognizer.GetAllTopics();
            string lowerInput = userInput.ToLower();

            foreach (string topic in topics)
            {
                if (lowerInput.Contains(topic))
                {
                    _memoryManager.RememberUserInfo("topic", topic);
                    _logger.LogAction("Topic Preference", $"Favorite topic: {topic}", "Memory");
                    break;
                }
            }
        }

        private bool IsGreeting(string input)
        {
            string[] greetings = { "hi", "hello", "hey", "greetings", "good morning", "good afternoon", "howdy" };
            foreach (string g in greetings)
            {
                if (input.ToLower().Contains(g))
                    return true;
            }
            return false;
        }

        private bool IsFarewell(string input)
        {
            string[] farewells = { "bye", "goodbye", "exit", "quit", "see you", "farewell", "cya" };
            foreach (string f in farewells)
            {
                if (input.ToLower().Contains(f))
                    return true;
            }
            return false;
        }

        private string GetGreetingResponse()
        {
            string name = _memoryManager.RecallUserInfo("name");
            List<string> greetings = new List<string>
            {
                $"Hello{(string.IsNullOrEmpty(name) ? "!" : $" {name}!")} Welcome to the Cybersecurity Awareness Assistant! \n\nI can help you with:\n•  Manage cybersecurity tasks\n•  Take a cybersecurity quiz\n•  Learn about online safety\n\nWhat would you like to do?",
                $"Hi{(string.IsNullOrEmpty(name) ? " there" : $" {name}")}! I'm your cybersecurity assistant!\n\nTry these commands:\n• 'Add task to enable 2FA'\n• 'Start quiz'\n• 'Tell me about phishing'",
                $"Greetings{(string.IsNullOrEmpty(name) ? "" : $" {name}")}!  Ready to boost your cybersecurity knowledge?\n\nType 'help' to see all available commands!"
            };
            Random rand = new Random();
            return greetings[rand.Next(greetings.Count)];
        }

        private string GetFarewellResponse()
        {
            string name = _memoryManager.RecallUserInfo("name");
            _logger.LogAction("Session Ended", "User ended conversation", "Session");

            List<string> farewells = new List<string>
            {
                $"Stay safe online{(string.IsNullOrEmpty(name) ? "!" : $", {name}!")} Remember to always think before you click! 🛡️",
                "Keep practicing good cybersecurity habits! Come back anytime to learn more!",
                "Thanks for learning about cybersecurity today! Stay vigilant and stay safe! "
            };
            Random rand = new Random();
            return farewells[rand.Next(farewells.Count)];
        }

        private string GetHelpResponse()
        {
            return @"📚 **Available Commands & Topics**

 **Cybersecurity Topics:**
• Password safety - strong passwords, managers, 2FA
• Phishing - identify and avoid email scams
• Privacy - protect your personal information
• Malware - virus protection and removal

 **Task Management:**
• 'Add task to [task description]' - Create a new task
• 'Show tasks' - View all your tasks
• 'Complete task [title]' - Mark a task as done
• 'Delete task [title]' - Remove a task

**Quiz:**
• 'Start quiz' - Begin cybersecurity quiz
• (During quiz) 'A', 'B', 'C', 'D' - Answer questions

 **Activity Log:**
• 'Show activity log' - View recent actions

 **General:**
• 'tell me more' - Get additional information
• 'summary' - View session statistics
• 'exit' or 'bye' - End conversation

What would you like to do today?";
        }

        private string GetSessionSummary()
        {
            UserProfile profile = _memoryManager.GetUserProfile();
            var logs = _logger.GetRecentLogs(5);

            string summary = $@" **Session Summary**

👤 User: {(string.IsNullOrEmpty(profile.Name) ? "Guest" : profile.Name)}
⏱️ Duration: {profile.GetSessionDuration()}
📚 Topics Discussed: {(profile.DiscussedTopics.Count > 0 ? string.Join(", ", profile.DiscussedTopics) : "None yet")}
{(string.IsNullOrEmpty(profile.FavoriteTopic) ? "" : $"⭐ Favorite Topic: {profile.FavoriteTopic}")}

 **Recent Activities:**";

            if (logs.Count > 0)
            {
                foreach (var log in logs.Take(3))
                {
                    summary += $"\n   • {log.DisplayText}";
                }
            }
            else
            {
                summary += "\n   No activities yet.";
            }

            summary += "\n\n You're building valuable cybersecurity knowledge! Keep learning and stay safe!";

            return summary;
        }
    }
}