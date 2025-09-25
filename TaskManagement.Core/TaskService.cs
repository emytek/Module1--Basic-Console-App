using System.Text.Json;

namespace TaskManagement.Core;

public class TaskService
{
    private readonly List<TaskItem> _tasks = new();
    private int _nextId = 1;
    private readonly string _storageFile;

    public TaskService(string storageFile = "tasks.json")
    {
        _storageFile = storageFile;
        Load();
    }

    public TaskItem AddTask(string title, DateTime? dueDate = null)
    {
        var task = new TaskItem
        {
            Id = _nextId++,
            Title = title,
            DueDate = dueDate
        };
        _tasks.Add(task);
        Save();
        return task;
    }

    public IEnumerable<TaskItem> GetAllTasks() => _tasks;

    public bool CompleteTask(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) return false;
        task.IsCompleted = true;
        Save();
        return true;
    }

    public bool DeleteTask(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) return false;
        _tasks.Remove(task);
        Save();
        return true;
    }

    private void Save()
    {
        var json = JsonSerializer.Serialize(_tasks, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_storageFile, json);
    }

    private void Load()
    {
        if (!File.Exists(_storageFile)) return;
        var json = File.ReadAllText(_storageFile);
        var loadedTasks = JsonSerializer.Deserialize<List<TaskItem>>(json);
        if (loadedTasks is not null)
        {
            _tasks.Clear();
            _tasks.AddRange(loadedTasks);
            _nextId = _tasks.Count > 0 ? _tasks.Max(t => t.Id) + 1 : 1;
        }
    }
}
