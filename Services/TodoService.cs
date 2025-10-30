using System;
using System.Collections.Generic;
using System.Linq;
using TodoApp.Models;

namespace TodoApp.Services
{
    public class TodoService
    {
        private List<TodoItem> tasks;
        private int nextId;
        private HashSet<string> categories;
        private readonly DataStorageService dataStorage;

        public TodoService()
        {
            dataStorage = new DataStorageService();
            var (loadedTasks, loadedCategories) = dataStorage.LoadTasks();
            
            tasks = loadedTasks;
            categories = loadedCategories;
            nextId = tasks.Count > 0 ? tasks.Max(t => t.Id) + 1 : 1;
            
            if (tasks.Count > 0)
            {
                Console.WriteLine($"Loaded {tasks.Count} tasks from storage.");
            }
        }

        public bool AddTask(string description, Priority priority = Priority.Medium, DateTime? dueDate = null, string category = "General")
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                Console.WriteLine("Error: Task description cannot be empty!");
                return false;
            }

            if (!string.IsNullOrEmpty(category))
            {
                categories.Add(category);
            }

            var task = new TodoItem(nextId++, description.Trim(), priority, dueDate, category);
            tasks.Add(task);
            SaveData();
            return true;
        }

        public void DisplayTasks(string filterCategory = null)
        {
            var filteredTasks = string.IsNullOrEmpty(filterCategory) 
                ? tasks 
                : tasks.Where(t => t.Category.Equals(filterCategory, StringComparison.OrdinalIgnoreCase));

            if (!filteredTasks.Any())
            {
                var message = string.IsNullOrEmpty(filterCategory) 
                    ? "\nNo tasks found." 
                    : $"\nNo tasks found in category '{filterCategory}'.";
                Console.WriteLine(message);
                return;
            }

            var header = string.IsNullOrEmpty(filterCategory) 
                ? "\n=== YOUR TASKS ===" 
                : $"\n=== TASKS - {filterCategory.ToUpper()} ===";
            Console.WriteLine(header);
            
            var sortedTasks = filteredTasks
                .OrderBy(t => t.IsCompleted)
                .ThenByDescending(t => t.IsOverdue())
                .ThenBy(t => t.DueDate ?? DateTime.MaxValue)
                .ThenByDescending(t => t.Priority)
                .ToList();
            
            foreach (var task in sortedTasks)
            {
                var color = task.IsOverdue() ? "\u001b[31m" : task.GetPriorityColor();
                Console.Write(color);
                Console.Write(task.ToString());
                Console.WriteLine(TodoItem.ResetColor);
            }
        }

        public bool CompleteTask(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                if (task.IsCompleted)
                {
                    Console.WriteLine("Task is already completed!");
                    return false;
                }
                task.IsCompleted = true;
                Console.WriteLine("Task marked as completed!");
                SaveData();
                return true;
            }
            else
            {
                Console.WriteLine("Task not found!");
                return false;
            }
        }

        public bool DeleteTask(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                tasks.Remove(task);
                Console.WriteLine("Task deleted!");
                SaveData();
                return true;
            }
            else
            {
                Console.WriteLine("Task not found!");
                return false;
            }
        }

        public int GetTaskCount()
        {
            return tasks.Count;
        }

        public List<TodoItem> GetAllTasks()
        {
            return tasks.ToList();
        }

        public void DisplayCategories()
        {
            Console.WriteLine("\n=== CATEGORIES ===");
            foreach (var category in categories.OrderBy(c => c))
            {
                var count = tasks.Count(t => t.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
                Console.WriteLine($"- {category} ({count} tasks)");
            }
        }

        public string GetCategoryFromUser()
        {
            Console.WriteLine("\nSelect category:");
            var categoryList = categories.OrderBy(c => c).ToList();
            
            for (int i = 0; i < categoryList.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {categoryList[i]}");
            }
            Console.WriteLine($"{categoryList.Count + 1}. Create new category");
            
            Console.Write($"Choose option (1-{categoryList.Count + 1}, default 1): ");
            var input = Console.ReadLine();
            
            if (int.TryParse(input, out int choice) && choice > 0 && choice <= categoryList.Count)
            {
                return categoryList[choice - 1];
            }
            else if (choice == categoryList.Count + 1)
            {
                Console.Write("Enter new category name: ");
                var newCategory = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(newCategory))
                {
                    categories.Add(newCategory);
                    SaveData();
                    return newCategory;
                }
            }
            
            return "General"; // Default
        }

        private void SaveData()
        {
            dataStorage.SaveTasks(tasks, categories);
        }

        public void DisplayStats()
        {
            var totalTasks = tasks.Count;
            var completedTasks = tasks.Count(t => t.IsCompleted);
            var pendingTasks = totalTasks - completedTasks;
            var overdueTasks = tasks.Count(t => t.IsOverdue());
            var dueSoonTasks = tasks.Count(t => t.IsDueSoon());

            Console.WriteLine("\n=== TASK STATISTICS ===");
            Console.WriteLine($"Total Tasks: {totalTasks}");
            Console.WriteLine($"Completed: {completedTasks}");
            Console.WriteLine($"Pending: {pendingTasks}");
            Console.WriteLine($"Overdue: {overdueTasks}");
            Console.WriteLine($"Due Soon (3 days): {dueSoonTasks}");
            
            if (totalTasks > 0)
            {
                var completionRate = (double)completedTasks / totalTasks * 100;
                Console.WriteLine($"Completion Rate: {completionRate:F1}%");
            }
        }

        public void SearchTasks(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                Console.WriteLine("❌ Search term cannot be empty!");
                return;
            }

            var matchingTasks = tasks
                .Where(t => t.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                           t.Category.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (!matchingTasks.Any())
            {
                Console.WriteLine($"\n🔍 No tasks found matching '{searchTerm}'.");
                return;
            }

            Console.WriteLine($"\n=== SEARCH RESULTS for '{searchTerm}' ===");
            foreach (var task in matchingTasks)
            {
                var color = task.IsOverdue() ? "\u001b[31m" : task.GetPriorityColor();
                Console.Write(color);
                Console.Write(task.ToString());
                Console.WriteLine(TodoItem.ResetColor);
            }
        }

        public bool MarkAllCompleted(string category = null)
        {
            var tasksToComplete = string.IsNullOrEmpty(category)
                ? tasks.Where(t => !t.IsCompleted).ToList()
                : tasks.Where(t => !t.IsCompleted && t.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();

            if (!tasksToComplete.Any())
            {
                Console.WriteLine("❌ No pending tasks to complete.");
                return false;
            }

            foreach (var task in tasksToComplete)
            {
                task.IsCompleted = true;
            }

            SaveData();
            Console.WriteLine($"✅ Marked {tasksToComplete.Count} task(s) as completed!");
            return true;
        }

        public bool DeleteCompleted()
        {
            var completedTasks = tasks.Where(t => t.IsCompleted).ToList();
            
            if (!completedTasks.Any())
            {
                Console.WriteLine("❌ No completed tasks to delete.");
                return false;
            }

            foreach (var task in completedTasks)
            {
                tasks.Remove(task);
            }

            SaveData();
            Console.WriteLine($"🗑️ Deleted {completedTasks.Count} completed task(s)!");
            return true;
        }

        public static Priority GetPriorityFromUser()
        {
            Console.WriteLine("Select priority:");
            Console.WriteLine("1. Low");
            Console.WriteLine("2. Medium (default)");
            Console.WriteLine("3. High");
            Console.Write("Enter choice (1-3, default 2): ");
            
            var input = Console.ReadLine();
            return input switch
            {
                "1" => Priority.Low,
                "3" => Priority.High,
                _ => Priority.Medium
            };
        }

        public static DateTime? GetDueDateFromUser()
        {
            Console.Write("Set due date? (y/n, default n): ");
            var response = Console.ReadLine()?.ToLower();
            
            if (response != "y" && response != "yes")
                return null;
                
            Console.WriteLine("Enter due date:");
            Console.WriteLine("1. Today");
            Console.WriteLine("2. Tomorrow");
            Console.WriteLine("3. In 3 days");
            Console.WriteLine("4. In a week");
            Console.WriteLine("5. Custom date (YYYY-MM-DD)");
            Console.Write("Choose option (1-5): ");
            
            var choice = Console.ReadLine();
            return choice switch
            {
                "1" => DateTime.Today,
                "2" => DateTime.Today.AddDays(1),
                "3" => DateTime.Today.AddDays(3),
                "4" => DateTime.Today.AddDays(7),
                "5" => GetCustomDate(),
                _ => null
            };
        }

        private static DateTime? GetCustomDate()
        {
            Console.Write("Enter date (YYYY-MM-DD): ");
            var input = Console.ReadLine();
            
            if (DateTime.TryParse(input, out DateTime date))
            {
                return date.Date;
            }
            
            Console.WriteLine("Invalid date format. Skipping due date.");
            return null;
        }
    }
}