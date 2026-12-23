namespace TASK_MANAGEMENT.Dtos
{
    public class TaskDto
    {
        public long Id { set; get; }
        public string Title { set; get; }
        public string? Description { set; get; }
        public DateTime FromDate { set; get; }
        public DateTime ToDate { set; get; }
        public long StatusId { set; get; }
        public long UserId { set; get; }
    }
}
