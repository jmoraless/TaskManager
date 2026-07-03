using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Domain.Entities
{
    public class TaskItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime CreatedDate { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        [Required]
        public TaskStatusEnum Status { get; set; }

        [Required]
        public int EstimatedHours { get; set; }

        [Required]
        public int EstimatedMinutes { get; set; }

        public int? ActualHours { get; set; }
        public int? ActualMinutes { get; set; }

        public DateTime? LastUpdated { get; set; }
    }

    public enum TaskStatusEnum
    {
        Pending = 0,
        InProgress = 1,
        Completed = 2,
        Cancelled = 3
    }
}