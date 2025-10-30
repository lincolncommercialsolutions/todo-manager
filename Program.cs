using System;
using TodoApp.Services;
using TodoApp.Models;

namespace TodoApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var todoService = new TodoService();
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("╔══════════════════════════════════════╗");
                Console.WriteLine("║           📝 TODO MANAGER            ║");
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.WriteLine("║  1. Add Task                         ║");
                Console.WriteLine("║  2. View All Tasks                   ║");
                Console.WriteLine("║  3. View Tasks by Category           ║");
                Console.WriteLine("║  4. Complete Task                    ║");
                Console.WriteLine("║  5. Delete Task                      ║");
                Console.WriteLine("║  6. View Categories                  ║");
                Console.WriteLine("║  7. Task Statistics                  ║");
                Console.WriteLine("║  8. Search Tasks                     ║");
                Console.WriteLine("║  9. Bulk Operations                  ║");
                Console.WriteLine("║  10. Exit                            ║");
                Console.WriteLine("╚══════════════════════════════════════╝");
                Console.Write("\n🎯 Select option (1-10): ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("📝 Enter task description: ");
                        var description = Console.ReadLine();
                        var priority = TodoService.GetPriorityFromUser();
                        var dueDate = TodoService.GetDueDateFromUser();
                        var category = todoService.GetCategoryFromUser();
                        if (todoService.AddTask(description, priority, dueDate, category))
                        {
                            Console.WriteLine("✅ Task added successfully!");
                        }
                        break;
                    case "2":
                        todoService.DisplayTasks();
                        break;
                    case "3":
                        todoService.DisplayCategories();
                        Console.Write("\n🔍 Enter category name to filter (or press Enter for all): ");
                        var filterCategory = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(filterCategory))
                        {
                            todoService.DisplayTasks(filterCategory.Trim());
                        }
                        else
                        {
                            todoService.DisplayTasks();
                        }
                        break;
                    case "4":
                        if (todoService.GetTaskCount() == 0)
                        {
                            Console.WriteLine("❌ No tasks available to complete.");
                            break;
                        }
                        todoService.DisplayTasks();
                        Console.Write("✅ Enter task ID to complete: ");
                        if (int.TryParse(Console.ReadLine(), out int completeId))
                        {
                            todoService.CompleteTask(completeId);
                        }
                        else
                        {
                            Console.WriteLine("❌ Invalid input! Please enter a valid task ID.");
                        }
                        break;
                    case "5":
                        if (todoService.GetTaskCount() == 0)
                        {
                            Console.WriteLine("❌ No tasks available to delete.");
                            break;
                        }
                        todoService.DisplayTasks();
                        Console.Write("🗑️ Enter task ID to delete: ");
                        if (int.TryParse(Console.ReadLine(), out int deleteId))
                        {
                            todoService.DeleteTask(deleteId);
                        }
                        else
                        {
                            Console.WriteLine("❌ Invalid input! Please enter a valid task ID.");
                        }
                        break;
                    case "6":
                        todoService.DisplayCategories();
                        break;
                    case "7":
                        todoService.DisplayStats();
                        break;
                    case "8":
                        Console.Write("🔍 Enter search term: ");
                        var searchTerm = Console.ReadLine();
                        todoService.SearchTasks(searchTerm);
                        break;
                    case "9":
                        Console.WriteLine("\n=== BULK OPERATIONS ===");
                        Console.WriteLine("1. Mark all tasks as completed");
                        Console.WriteLine("2. Mark all tasks in category as completed");
                        Console.WriteLine("3. Delete all completed tasks");
                        Console.Write("Choose option (1-3): ");
                        var bulkChoice = Console.ReadLine();
                        
                        switch (bulkChoice)
                        {
                            case "1":
                                todoService.MarkAllCompleted();
                                break;
                            case "2":
                                todoService.DisplayCategories();
                                Console.Write("Enter category name: ");
                                var categoryName = Console.ReadLine();
                                todoService.MarkAllCompleted(categoryName);
                                break;
                            case "3":
                                Console.Write("⚠️ Are you sure you want to delete all completed tasks? (y/n): ");
                                var confirm = Console.ReadLine()?.ToLower();
                                if (confirm == "y" || confirm == "yes")
                                {
                                    todoService.DeleteCompleted();
                                }
                                else
                                {
                                    Console.WriteLine("❌ Operation cancelled.");
                                }
                                break;
                            default:
                                Console.WriteLine("❌ Invalid choice!");
                                break;
                        }
                        break;
                    case "10":
                        Console.WriteLine("\n✅ Thank you for using Todo Manager!");
                        Console.WriteLine("📁 Your tasks have been saved automatically.");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("❌ Invalid option! Please select 1-10.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\n⏸️  Press any key to continue...");
                    Console.ReadKey();
                }
            }
        }
    }
}