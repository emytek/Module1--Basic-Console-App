using TaskManagement.Core;
using Xunit;

public class TaskServiceTests
{
    [Fact]
    public void AddTask_ShouldAssignIdAndPersist()
    {
        var service = new TaskService("test_tasks.json");
        var task = service.AddTask("Test Task");
        Assert.Equal("Test Task", task.Title);
        Assert.True(task.Id > 0);
    }

    [Fact]
    public void CompleteTask_ShouldMarkTaskAsCompleted()
    {
        var service = new TaskService("test_tasks.json");
        var task = service.AddTask("Complete Me");
        var result = service.CompleteTask(task.Id);
        Assert.True(result);
        Assert.True(service.GetAllTasks().First(t => t.Id == task.Id).IsCompleted);
    }

    [Fact]
    public void DeleteTask_ShouldRemoveTask()
    {
        var service = new TaskService("test_tasks.json");
        var task = service.AddTask("Delete Me");
        var result = service.DeleteTask(task.Id);
        Assert.True(result);
        Assert.DoesNotContain(service.GetAllTasks(), t => t.Id == task.Id);
    }
}
