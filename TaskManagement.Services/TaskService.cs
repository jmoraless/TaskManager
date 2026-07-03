using TaskManagement.Domain.Entities;
using TaskManagement.Data.Repositories;

namespace TaskManagement.Services
{
    public class TaskService
    {
        private readonly ITaskRepository _repository;

        public TaskService(ITaskRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<TaskItem>> GetAllTasksAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<TaskItem?> GetTaskByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<TaskItem> CreateTaskAsync(TaskItem task)
        {
            if (task.EstimatedHours < 0 || task.EstimatedMinutes < 0)
                throw new ArgumentException("El tiempo estimado debe ser positivo");

            if (task.EstimatedMinutes >= 60)
                throw new ArgumentException("Los minutos deben ser entre 0 y 59");

            task.Status = TaskStatusEnum.Pending;
            return await _repository.CreateAsync(task);
        }

        public async Task<TaskItem> UpdateTaskAsync(TaskItem task)
        {
            var existingTask = await _repository.GetByIdAsync(task.Id);
            if (existingTask == null)
                throw new ArgumentException("Tarea no encontrada");

            task.CreatedDate = existingTask.CreatedDate;
            task.StartDate = existingTask.StartDate;
            task.EndDate = existingTask.EndDate;

            return await _repository.UpdateAsync(task);
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<TaskItem> UpdateTaskStatusAsync(int taskId, TaskStatusEnum newStatus)
        {
            var task = await _repository.GetByIdAsync(taskId);
            if (task == null)
                throw new ArgumentException("Tarea no encontrada");

            await _repository.UpdateStatusAsync(taskId, newStatus);
            var updatedTask = await _repository.GetByIdAsync(taskId);
            return updatedTask ?? throw new InvalidOperationException("No se pudo recuperar la tarea actualizada");
        }

        public async Task<IEnumerable<TaskItem>> GetTasksByStatusAsync(TaskStatusEnum status)
        {
            return await _repository.GetByStatusAsync(status);
        }

        public async Task<IEnumerable<TaskItem>> GetActiveTasksAsync()
        {
            return await _repository.GetActiveTasksAsync();
        }

        public TimeSpan GetElapsedTimeForTask(TaskItem task)
        {
            if (task.StartDate.HasValue && task.Status == TaskStatusEnum.InProgress)
            {
                return DateTime.UtcNow - task.StartDate.Value;
            }
            else if (task.StartDate.HasValue && task.EndDate.HasValue)
            {
                return task.EndDate.Value - task.StartDate.Value;
            }
            return TimeSpan.Zero;
        }

        public string FormatElapsedTime(TimeSpan elapsed)
        {
            if (elapsed.TotalDays >= 1)
            {
                return $"{elapsed.Days}d {elapsed.Hours}h {elapsed.Minutes}m";
            }
            else if (elapsed.TotalHours >= 1)
            {
                return $"{elapsed.Hours}h {elapsed.Minutes}m";
            }
            else
            {
                return $"{elapsed.Minutes}m {elapsed.Seconds}s";
            }
        }

        public string GetStatusName(TaskStatusEnum status)
        {
            return status switch
            {
                TaskStatusEnum.Pending => "Pendiente",
                TaskStatusEnum.InProgress => "En Progreso",
                TaskStatusEnum.Completed => "Completada",
                TaskStatusEnum.Cancelled => "Cancelada",
                _ => "Desconocido"
            };
        }

        public string GetStatusBadgeClass(TaskStatusEnum status)
        {
            return status switch
            {
                TaskStatusEnum.Pending => "bg-warning",
                TaskStatusEnum.InProgress => "bg-primary",
                TaskStatusEnum.Completed => "bg-success",
                TaskStatusEnum.Cancelled => "bg-danger",
                _ => "bg-secondary"
            };
        }
    }
}