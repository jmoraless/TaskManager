using Microsoft.EntityFrameworkCore;
using TaskManagement.Data.Context;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Data.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ApplicationDbContext _context;

        public TaskRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskItem>> GetAllAsync()
        {
            return await _context.Tasks
                .OrderByDescending(t => t.CreatedDate)
                .ToListAsync();
        }

        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _context.Tasks.FindAsync(id);
        }

        public async Task<TaskItem> CreateAsync(TaskItem task)
        {
            task.CreatedDate = DateTime.UtcNow;
            task.LastUpdated = DateTime.UtcNow;
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task<TaskItem> UpdateAsync(TaskItem task)
        {
            task.LastUpdated = DateTime.UtcNow;
            _context.Entry(task).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
                return false;

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<TaskItem>> GetByStatusAsync(TaskStatusEnum status)
        {
            return await _context.Tasks
                .Where(t => t.Status == status)
                .OrderByDescending(t => t.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskItem>> GetActiveTasksAsync()
        {
            return await _context.Tasks
                .Where(t => t.Status == TaskStatusEnum.Pending || t.Status == TaskStatusEnum.InProgress)
                .OrderByDescending(t => t.CreatedDate)
                .ToListAsync();
        }

        public async Task<int> UpdateStatusAsync(int taskId, TaskStatusEnum newStatus)
        {
            var task = await _context.Tasks.FindAsync(taskId);
            if (task == null)
                return 0;

            task.Status = newStatus;
            task.LastUpdated = DateTime.UtcNow;

            if (newStatus == TaskStatusEnum.InProgress && !task.StartDate.HasValue)
                task.StartDate = DateTime.UtcNow;
            else if (newStatus == TaskStatusEnum.Completed && !task.EndDate.HasValue)
                task.EndDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return taskId;
        }
    }
}