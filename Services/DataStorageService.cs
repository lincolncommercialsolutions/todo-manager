using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using TodoApp.Models;

namespace TodoApp.Services
{
    public class DataStorageService
    {
        private readonly string dataFilePath;
        private readonly JsonSerializerOptions jsonOptions;

        public DataStorageService(string fileName = "todos.json")
        {
            var appDataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TodoApp");
            Directory.CreateDirectory(appDataPath);
            dataFilePath = Path.Combine(appDataPath, fileName);
            
            jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        public bool SaveTasks(List<TodoItem> tasks, HashSet<string> categories)
        {
            try
            {
                var data = new
                {
                    Tasks = tasks,
                    Categories = categories,
                    LastSaved = DateTime.Now
                };

                var jsonString = JsonSerializer.Serialize(data, jsonOptions);
                File.WriteAllText(dataFilePath, jsonString);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving data: {ex.Message}");
                return false;
            }
        }

        public (List<TodoItem> tasks, HashSet<string> categories) LoadTasks()
        {
            try
            {
                if (!File.Exists(dataFilePath))
                {
                    return (new List<TodoItem>(), new HashSet<string> { "General", "Work", "Personal", "Shopping", "Health" });
                }

                var jsonString = File.ReadAllText(dataFilePath);
                var data = JsonSerializer.Deserialize<JsonElement>(jsonString, jsonOptions);

                var tasks = new List<TodoItem>();
                var categories = new HashSet<string> { "General", "Work", "Personal", "Shopping", "Health" };

                if (data.TryGetProperty("tasks", out var tasksElement))
                {
                    foreach (var taskElement in tasksElement.EnumerateArray())
                    {
                        var task = JsonSerializer.Deserialize<TodoItem>(taskElement.GetRawText(), jsonOptions);
                        if (task != null)
                        {
                            tasks.Add(task);
                        }
                    }
                }

                if (data.TryGetProperty("categories", out var categoriesElement))
                {
                    foreach (var categoryElement in categoriesElement.EnumerateArray())
                    {
                        var category = categoryElement.GetString();
                        if (!string.IsNullOrEmpty(category))
                        {
                            categories.Add(category);
                        }
                    }
                }

                return (tasks, categories);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading data: {ex.Message}");
                return (new List<TodoItem>(), new HashSet<string> { "General", "Work", "Personal", "Shopping", "Health" });
            }
        }

        public string GetDataFilePath()
        {
            return dataFilePath;
        }
    }
}