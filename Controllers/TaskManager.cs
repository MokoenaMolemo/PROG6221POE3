using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CybersecurityChatbotWPF.Database;
using CybersecurityChatbotWPF.Models;

namespace CybersecurityChatbotWPF.Controllers
{
    public class TaskManager
    {
        private DatabaseHelper _dbHelper;
        private ActivityLogger _logger;

        public TaskManager(ActivityLogger logger)
        {
            _dbHelper = new DatabaseHelper();
            _logger = logger;
        }

        public string AddTask(string title, string description = "", string reminderDate = "")
        {
            if (string.IsNullOrWhiteSpace(title))
                return "Please specify a task title.";

            var task = new Models.Task
            {
                Title = title,
                Description = string.IsNullOrEmpty(description) ? title : description,
                IsCompleted = false
            };

            if (!string.IsNullOrEmpty(reminderDate) && DateTime.TryParse(reminderDate, out DateTime reminder))
            {
                task.ReminderDate = reminder;
            }

            int taskId = _dbHelper.AddTask(task);
            if (taskId > 0)
            {
                string message = $" Task added: '{title}'";
                if (task.ReminderDate.HasValue)
                {
                    message += $" with reminder on {task.ReminderDate.Value:yyyy-MM-dd HH:mm}";
                }

                _logger.LogAction("Add Task", $"Added task: {title}", "Task");
                return message;
            }

            return " Failed to add task. Please try again.";
        }

        public string ListTasks(bool includeCompleted = false)
        {
            var tasks = _dbHelper.GetTasks(includeCompleted);

            if (!tasks.Any())
                return " No tasks found. Add a task using 'Add task to...'";

            var result = " **Your Cybersecurity Tasks:**\n\n";
            for (int i = 0; i < tasks.Count; i++)
            {
                var task = tasks[i];
                result += $"{i + 1}. {task.Title}\n";
                result += $"    {task.Description}\n";
                result += $"    Created: {task.CreatedAt:yyyy-MM-dd HH:mm}\n";
                result += $"    Reminder: {task.ReminderDisplay}\n";
                result += $"    Status: {task.Status}\n\n";
            }

            _logger.LogAction("List Tasks", $"Viewed {tasks.Count} tasks", "Task");
            return result;
        }

        public string CompleteTask(string taskIdentifier)
        {
            var tasks = _dbHelper.GetTasks(false);
            Models.Task taskToComplete = null;

            // Try to find by ID or title
            if (int.TryParse(taskIdentifier, out int id))
            {
                taskToComplete = tasks.FirstOrDefault(t => t.Id == id);
            }
            else
            {
                taskToComplete = tasks.FirstOrDefault(t =>
                    t.Title.Contains(taskIdentifier, StringComparison.OrdinalIgnoreCase));
            }

            if (taskToComplete == null)
                return $" Task '{taskIdentifier}' not found.";

            taskToComplete.IsCompleted = true;
            if (_dbHelper.UpdateTask(taskToComplete))
            {
                _logger.LogAction("Complete Task", $"Completed task: {taskToComplete.Title}", "Task");
                return $" Task '{taskToComplete.Title}' marked as completed!";
            }

            return " Failed to complete task.";
        }

        public string DeleteTask(string taskIdentifier)
        {
            var tasks = _dbHelper.GetTasks(true);
            Models.Task taskToDelete = null;

            if (int.TryParse(taskIdentifier, out int id))
            {
                taskToDelete = tasks.FirstOrDefault(t => t.Id == id);
            }
            else
            {
                taskToDelete = tasks.FirstOrDefault(t =>
                    t.Title.Contains(taskIdentifier, StringComparison.OrdinalIgnoreCase));
            }

            if (taskToDelete == null)
                return $" Task '{taskIdentifier}' not found.";

            if (_dbHelper.DeleteTask(taskToDelete.Id))
            {
                _logger.LogAction("Delete Task", $"Deleted task: {taskToDelete.Title}", "Task");
                return $" Task '{taskToDelete.Title}' has been deleted.";
            }

            return " Failed to delete task.";
        }

        public string CheckReminders()
        {
            var tasks = _dbHelper.GetTasks(false);
            var dueTasks = tasks.Where(t => t.ReminderDate.HasValue && t.ReminderDate.Value <= DateTime.Now.AddDays(1));

            if (!dueTasks.Any())
                return " No upcoming reminders.";

            var result = " **Upcoming Reminders:**\n\n";
            foreach (var task in dueTasks)
            {
                result += $"• {task.Title} - Due on {task.ReminderDate.Value:yyyy-MM-dd HH:mm}\n";
            }

            _logger.LogAction("Check Reminders", $"Found {dueTasks.Count()} upcoming reminders", "Reminder");
            return result;
        }
    }
}