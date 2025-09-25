using TaskManagement.Core;

namespace TaskManagement.Infrastructure;

public interface ITaskRepository
{
    Task<IEnumerable<TaskItem>> GetAllAsync();
    Task<TaskItem?> GetByIdAsync(int id);
    Task<TaskItem> AddAsync(TaskItem task);
    Task<bool> DeleteAsync(int id);
    Task<TaskItem?> UpdateAsync(TaskItem task);
}
