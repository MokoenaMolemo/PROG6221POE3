using System;
using System.Collections.Generic;
using System.Linq;
using CybersecurityChatbotWPF.Models;

namespace CybersecurityChatbotWPF.Controllers
{
    public class QuizManager
    {
        private List<QuizQuestion> _questions;
        private int _currentQuestionIndex;
        private int _score;
        private bool _isQuizActive;
        private ActivityLogger _logger;

        public QuizManager(ActivityLogger logger)
        {
            _logger = logger;
            InitializeQuestions();
            ResetQuiz();
        }

        private void InitializeQuestions()
        {
            _questions = new List<QuizQuestion>
            {
                new QuizQuestion
                {
                    Question = "What should you do if you receive an email asking for your password?",
                    Options = new List<string> { "Reply with your password", "Delete the email", "Report it as phishing", "Ignore it" },
                    CorrectAnswerIndex = 2,
                    Explanation = "Reporting phishing emails helps prevent scams and protects others.",
                    Category = "Phishing"
                },
                new QuizQuestion
                {
                    Question = "Which of the following is a strong password?",
                    Options = new List<string> { "password123", "MyBirthday1990", "P@ssw0rd!", "PurpleMonkey!@#2024" },
                    CorrectAnswerIndex = 3,
                    Explanation = "Strong passwords use a mix of uppercase, lowercase, numbers, and special characters.",
                    Category = "Password Safety"
                },
                new QuizQuestion
                {
                    Question = "What does 'https' indicate in a URL?",
                    Options = new List<string> { "The website is secure", "The website is fast", "The website is free", "The website is popular" },
                    CorrectAnswerIndex = 0,
                    Explanation = "HTTPS indicates a secure connection with encrypted data transfer.",
                    Category = "Safe Browsing"
                },
                new QuizQuestion
                {
                    Question = "What is social engineering?",
                    Options = new List<string> { "Building social networks", "Manipulating people to reveal information", "Engineering social media", "Creating social programs" },
                    CorrectAnswerIndex = 1,
                    Explanation = "Social engineering manipulates people into revealing confidential information.",
                    Category = "Social Engineering"
                },
                new QuizQuestion
                {
                    Question = "How often should you update your passwords?",
                    Options = new List<string> { "Never", "Every 3-6 months", "Every year", "Only when forced" },
                    CorrectAnswerIndex = 1,
                    Explanation = "Regular password updates reduce the risk of unauthorized access.",
                    Category = "Password Safety"
                },
                new QuizQuestion
                {
                    Question = "What is malware?",
                    Options = new List<string> { "A type of hardware", "Malicious software", "A security feature", "A web browser" },
                    CorrectAnswerIndex = 1,
                    Explanation = "Malware is malicious software designed to damage or disrupt systems.",
                    Category = "Malware"
                },
                new QuizQuestion
                {
                    Question = "True or False: You should use the same password for all accounts.",
                    Options = new List<string> { "True", "False" },
                    CorrectAnswerIndex = 1,
                    Explanation = "Using unique passwords for each account prevents a single breach from compromising all accounts.",
                    Category = "Password Safety"
                },
                new QuizQuestion
                {
                    Question = "What is two-factor authentication (2FA)?",
                    Options = new List<string> { "Two passwords", "Two-step verification process", "Two security questions", "Two-factor login" },
                    CorrectAnswerIndex = 1,
                    Explanation = "2FA adds an extra layer of security by requiring two forms of verification.",
                    Category = "Security"
                },
                new QuizQuestion
                {
                    Question = "What should you do with a suspicious link?",
                    Options = new List<string> { "Click it to check", "Forward it to friends", "Hover to verify before clicking", "Share on social media" },
                    CorrectAnswerIndex = 2,
                    Explanation = "Always hover over links to see the actual URL before clicking.",
                    Category = "Safe Browsing"
                },
                new QuizQuestion
                {
                    Question = "What is the safest way to store passwords?",
                    Options = new List<string> { "In a notebook", "In a password manager", "In a text file", "In your email" },
                    CorrectAnswerIndex = 1,
                    Explanation = "Password managers securely store and generate strong passwords.",
                    Category = "Password Safety"
                },
                new QuizQuestion
                {
                    Question = "True or False: Public WiFi is always safe to use.",
                    Options = new List<string> { "True", "False" },
                    CorrectAnswerIndex = 1,
                    Explanation = "Public WiFi networks can be insecure and vulnerable to attacks.",
                    Category = "Safe Browsing"
                },
                new QuizQuestion
                {
                    Question = "What is ransomware?",
                    Options = new List<string> { "A type of antivirus", "Malware that locks your files", "A security update", "A web browser" },
                    CorrectAnswerIndex = 1,
                    Explanation = "Ransomware encrypts your files and demands payment for their release.",
                    Category = "Malware"
                }
            };
        }

        public void ResetQuiz()
        {
            _currentQuestionIndex = 0;
            _score = 0;
            _isQuizActive = false;
        }

        public string StartQuiz()
        {
            ResetQuiz();
            _isQuizActive = true;
            _logger.LogAction("Quiz Started", "User started cybersecurity quiz", "Quiz");

            return $" **Cybersecurity Quiz Started!**\n\n" +
                   $"You'll answer {_questions.Count} questions.\n" +
                   $"Type your answer (A, B, C, D) or the number.\n\n" +
                   GetCurrentQuestion();
        }

        public string GetCurrentQuestion()
        {
            if (!_isQuizActive)
                return "The quiz is not active. Type 'start quiz' to begin.";

            if (_currentQuestionIndex >= _questions.Count)
                return GetQuizResults();

            var question = _questions[_currentQuestionIndex];
            string result = $"**Question {_currentQuestionIndex + 1} of {_questions.Count}**\n\n";
            result += $"{question.Question}\n\n";

            for (int i = 0; i < question.Options.Count; i++)
            {
                char letter = (char)('A' + i);
                result += $"{letter}. {question.Options[i]}\n";
            }

            return result;
        }

        public string SubmitAnswer(string answer)
        {
            if (!_isQuizActive)
                return "The quiz is not active. Type 'start quiz' to begin.";

            if (_currentQuestionIndex >= _questions.Count)
                return GetQuizResults();

            var question = _questions[_currentQuestionIndex];
            int userChoice = -1;

            // Check if answer is letter (A, B, C, D)
            if (answer.Length == 1 && char.IsLetter(answer[0]))
            {
                char letter = char.ToUpper(answer[0]);
                userChoice = letter - 'A';
            }
            // Check if answer is number
            else if (int.TryParse(answer, out int number))
            {
                userChoice = number - 1;
            }
            // Check if answer contains option text
            else
            {
                for (int i = 0; i < question.Options.Count; i++)
                {
                    if (question.Options[i].Contains(answer, StringComparison.OrdinalIgnoreCase))
                    {
                        userChoice = i;
                        break;
                    }
                }
            }

            if (userChoice < 0 || userChoice >= question.Options.Count)
            {
                return $" Invalid answer. Please select A, B, C, or D.\n\n{GetCurrentQuestion()}";
            }

            // Check answer
            bool isCorrect = userChoice == question.CorrectAnswerIndex;
            if (isCorrect)
                _score++;

            string result = isCorrect ? " Correct!" : $" Incorrect. The correct answer was {question.Options[question.CorrectAnswerIndex]}.";
            result += $"\n\n {question.Explanation}\n\n";

            _currentQuestionIndex++;
            _logger.LogAction("Quiz Progress", $"Answered question {_currentQuestionIndex}/{_questions.Count} - {(isCorrect ? "Correct" : "Incorrect")}", "Quiz");

            if (_currentQuestionIndex >= _questions.Count)
            {
                result += GetQuizResults();
                _isQuizActive = false;
                _logger.LogAction("Quiz Completed", $"Score: {_score}/{_questions.Count}", "Quiz");
            }
            else
            {
                result += GetCurrentQuestion();
            }

            return result;
        }

        public string GetQuizResults()
        {
            int total = _questions.Count;
            double percentage = (_score / (double)total) * 100;
            string feedback;

            if (percentage >= 90)
                feedback = " Outstanding! You're a cybersecurity expert!";
            else if (percentage >= 70)
                feedback = " Great job! You have strong cybersecurity knowledge!";
            else if (percentage >= 50)
                feedback = " Good effort! Keep learning to stay safe online!";
            else
                feedback = " Keep practicing! Cybersecurity is important for everyone!";

            return $" **Quiz Completed!**\n\n" +
                   $"Your Score: {_score}/{total} ({percentage:F0}%)\n\n" +
                   $"{feedback}\n\n" +
                   $"Type 'start quiz' to try again!";
        }

        public bool IsQuizActive => _isQuizActive;
    }
}