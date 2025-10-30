# 📝 Todo Manager

A simple yet powerful command-line todo application built with C# and .NET 8. I created this to help manage my daily tasks more effectively, and it's grown into something pretty useful!

## 🌟 What it does

This isn't just another basic todo app. It's got all the features I actually use day-to-day:

- **Smart task organization** with priorities (High, Medium, Low) and categories
- **Due dates and deadlines** with overdue warnings 
- **Persistent storage** - your tasks stick around between sessions
- **Search functionality** to quickly find what you're looking for
- **Bulk operations** for managing multiple tasks at once
- **Progress tracking** with completion statistics

## 🚀 Getting started

Make sure you have [.NET 8.0](https://dotnet.microsoft.com/download/dotnet/8.0) installed, then:

```bash
git clone https://github.com/lincolncommercialsolutions/todo-manager.git
cd todo-manager
dotnet run
```

That's it! The app will create its data files automatically.

## 💡 How to use it

The interface is pretty straightforward - just follow the numbered menu options:

1. **Add Task** - Create new tasks with priorities, due dates, and categories
2. **View Tasks** - See all your tasks sorted intelligently 
3. **Filter by Category** - Focus on specific areas (Work, Personal, etc.)
4. **Complete/Delete** - Mark tasks done or remove them entirely
5. **Search** - Find tasks by description or category
6. **Statistics** - Track your productivity and progress
7. **Bulk Operations** - Manage multiple tasks efficiently

## 🎨 Features I'm proud of

- **Color-coded priorities** - High priority tasks show in red, medium in yellow, low in green
- **Overdue warnings** - Tasks past their due date get highlighted automatically
- **Smart sorting** - Incomplete tasks show first, sorted by due date and priority
- **Category system** - Organize tasks into Work, Personal, Shopping, Health, or create your own
- **Data persistence** - Everything saves automatically to JSON files in your local app data

## 🔧 Technical stuff

Built with:
- C# and .NET 8.0
- System.Text.Json for data storage
- Console-based UI with color support

The app stores your data locally in your user profile's application data folder, so it's private and works offline.

## 🤝 Contributing

This started as a personal project, but if you find bugs or have ideas for improvements, feel free to open an issue or submit a pull request!

## 📄 License

MIT License - feel free to use this however you'd like.

---

*Built with ☕ and determination to stay organized!*