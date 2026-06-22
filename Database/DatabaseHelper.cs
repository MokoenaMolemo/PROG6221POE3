using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using CybersecurityChatbotWPF.Models;

namespace CybersecurityChatbotWPF.Database
{
    public class DatabaseHelper
    {
        private string _connectionString;

        public DatabaseHelper()
        {
            //connection string with password
            _connectionString = "Server=localhost;Database=cybersecurity_chatbot;Uid=root;Pwd=Molemo@23;";
        }

        public int AddTask(Models.Task task)
        {
            try
            {
                using var connection = new MySqlConnection(_connectionString);
                connection.Open();

                string query = @"
                    INSERT INTO tasks (title, description, reminder_date, is_completed, created_at)
                    VALUES (@title, @description, @reminderDate, @isCompleted, @createdAt);
                    SELECT LAST_INSERT_ID();";

                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@title", task.Title);
                command.Parameters.AddWithValue("@description", task.Description ?? string.Empty);
                command.Parameters.AddWithValue("@reminderDate", task.ReminderDate ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@isCompleted", task.IsCompleted);
                command.Parameters.AddWithValue("@createdAt", DateTime.Now);

                return Convert.ToInt32(command.ExecuteScalar());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Add task error: {ex.Message}");
                return -1;
            }
        }

        public List<Models.Task> GetTasks(bool includeCompleted = false)
        {
            var tasks = new List<Models.Task>();

            try
            {
                using var connection = new MySqlConnection(_connectionString);
                connection.Open();

                string query = includeCompleted ?
                    "SELECT * FROM tasks ORDER BY created_at DESC" :
                    "SELECT * FROM tasks WHERE is_completed = FALSE ORDER BY created_at DESC";

                using var command = new MySqlCommand(query, connection);
                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    tasks.Add(new Models.Task
                    {
                        Id = reader.GetInt32("id"),
                        Title = reader.GetString("title"),
                        Description = reader.GetString("description"),
                        ReminderDate = reader.IsDBNull(reader.GetOrdinal("reminder_date")) ? null : reader.GetDateTime("reminder_date"),
                        IsCompleted = reader.GetBoolean("is_completed"),
                        CreatedAt = reader.GetDateTime("created_at")
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get tasks error: {ex.Message}");
            }

            return tasks;
        }

        public bool UpdateTask(Models.Task task)
        {
            try
            {
                using var connection = new MySqlConnection(_connectionString);
                connection.Open();

                string query = @"
                    UPDATE tasks 
                    SET title = @title, description = @description, 
                        reminder_date = @reminderDate, is_completed = @isCompleted
                    WHERE id = @id";

                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@title", task.Title);
                command.Parameters.AddWithValue("@description", task.Description ?? string.Empty);
                command.Parameters.AddWithValue("@reminderDate", task.ReminderDate ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@isCompleted", task.IsCompleted);
                command.Parameters.AddWithValue("@id", task.Id);

                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Update task error: {ex.Message}");
                return false;
            }
        }

        public bool DeleteTask(int taskId)
        {
            try
            {
                using var connection = new MySqlConnection(_connectionString);
                connection.Open();

                string query = "DELETE FROM tasks WHERE id = @id";
                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", taskId);

                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Delete task error: {ex.Message}");
                return false;
            }
        }
    }
}