using System;

namespace TodoApp.Models
{
    public class TodoItem
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
        public Priority Priority { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string Category { get; set; }

        public TodoItem(int id, string description, Priority priority = Priority.Medium, DateTime? dueDate = null, string category = "General")
        {
            Id = id;
            Description = description;
            IsCompleted = false;
            Priority = priority;
            CreatedDate = DateTime.Now;
            DueDate = dueDate;
            Category = category;
        }

        public override string ToString()
        {
            var status = IsCompleted ? "[X]" : "[ ]";
            var prioritySymbol = Priority switch
            {
                Priority.High => "🔴",
                Priority.Medium => "🟡",
                Priority.Low => "🟢",
                _ => "⚪"
            };
            
            var dueDateStr = DueDate.HasValue ? $" | Due: {DueDate.Value:MMM dd}" : "";
            var overdueWarning = IsOverdue() ? " ⚠️ OVERDUE" : "";
            var categoryStr = !string.IsNullOrEmpty(Category) && Category != "General" ? $" [#{Category}]" : "";
            
            return $"{Id}. {status} {prioritySymbol} [{Priority}] {Description}{categoryStr}{dueDateStr}{overdueWarning}";
        }

        public string GetPriorityColor()
        {
            return Priority switch
            {
                Priority.High => "\u001b[31m",    // Red
                Priority.Medium => "\u001b[33m",  // Yellow
                Priority.Low => "\u001b[32m",     // Green
                _ => "\u001b[37m"                 // White
            };
        }

        public static string ResetColor => "\u001b[0m";

        public bool IsOverdue()
        {
            return DueDate.HasValue && !IsCompleted && DateTime.Now.Date > DueDate.Value.Date;
        }

        public bool IsDueSoon(int days = 3)
        {
            return DueDate.HasValue && !IsCompleted && 
                   DateTime.Now.Date <= DueDate.Value.Date && 
                   (DueDate.Value.Date - DateTime.Now.Date).TotalDays <= days;
        }
    }
}