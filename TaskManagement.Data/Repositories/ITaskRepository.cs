using TaskManagement.Domain.Entities;

namespace TaskManagement.Data.Repositories
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskItem>> GetAllAsync();
        Task<TaskItem?> GetByIdAsync(int id);
        Task<TaskItem> CreateAsync(TaskItem task);
        Task<TaskItem> UpdateAsync(TaskItem task);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<TaskItem>> GetByStatusAsync(TaskStatusEnum status);
        Task<IEnumerable<TaskItem>> GetActiveTasksAsync();
        Task<int> UpdateStatusAsync(int taskId, TaskStatusEnum newStatus);
    }
}