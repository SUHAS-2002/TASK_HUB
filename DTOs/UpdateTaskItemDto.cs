using System.ComponentModel.DataAnnotations;
using TaskHub.Enums;

namespace TaskHub.DTOs
{
    public class UpdateTaskItemDto
    {
        [StringLength(200, MinimumLength = 5)]
        public string Title { get; set; }

        [StringLength(1000)]
        public string Description { get; set; }

        public TaskPriority? Priority { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? DueDate { get; set; }
    }
}