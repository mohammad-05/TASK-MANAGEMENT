using System.ComponentModel.DataAnnotations;

namespace TASK_MANAGEMENT.Dtos
{
    public class AddTaskDto
    {
        [Required]
        public string Title { set; get; }
        public string? Description { set; get; }
        [Required]
        public DateTime ? FromDate { set; get; }
        [Required]
        public DateTime ? ToDate { set; get; }
        [Required]
        public long ? StatusId { set; get; }
        public long ? UserId { set; get; }
    }
}
