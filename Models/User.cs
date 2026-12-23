namespace TASK_MANAGEMENT.Models
{
    public class User
    {
        public long Id { set; get; }
        public string UserName { set; get; }
        public string Email { set; get; }
        public string HashedPassword { set; get; }
    }
}
