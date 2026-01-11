namespace TaskManagerMVC.Models
{
    public class TaskModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Priority { get; set; } = "Normal";
    }
}