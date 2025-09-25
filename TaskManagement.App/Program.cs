using TaskManagement.Core;

var service = new TaskService();

Console.WriteLine("Task Management App (Module A)");
Console.WriteLine("Commands: add <title>, list, complete <id>, delete <id>, exit");

while (true)
{
    Console.Write("> ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input)) continue;
    var parts = input.Split(" ", 2);
    var command = parts[0].ToLower();
    var arg = parts.Length > 1 ? parts[1] : "";

    switch (command)
    {
        case "add":
            var task = service.AddTask(arg);
            Console.WriteLine($"Added Task {task.Id}: {task.Title}");
            break;
        case "list":
            foreach (var t in service.GetAllTasks())
            {
                var status = t.IsCompleted ? "[X]" : "[ ]";
                Console.WriteLine($"{t.Id}. {status} {t.Title} (Due: {t.DueDate?.ToShortDateString() ?? "N/A"})");
            }
            break;
        case "complete":
            if (int.TryParse(arg, out var completeId) && service.CompleteTask(completeId))
                Console.WriteLine($"Task {completeId} marked completed.");
            else Console.WriteLine("Task not found.");
            break;
        case "delete":
            if (int.TryParse(arg, out var deleteId) && service.DeleteTask(deleteId))
                Console.WriteLine($"Task {deleteId} deleted.");
            else Console.WriteLine("Task not found.");
            break;
        case "exit":
            return;
        default:
            Console.WriteLine("Unknown command.");
            break;
    }
}
