namespace TaskManagement.Models
{

    public static enum PriorityLevel
    {
        Low,
        Medium,
        High
    }
    public class TaskItem
    {
        private static int nextId = 1;

        TaskItem()
        {
            TaskId = nextId++;
            createdAt = DateTime.Now;
        }

        public int TaskId { get; private set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public PriorityLevel Priority { get; set; }
        public bool IsCompleted { get; set; } = false;
        public DateTime CreatedAt { get; private set; }

        public override string ToString()
        {
            return $"[TaskId: {TaskId}, Title: {Title}, Description: {Description}, Priority: {Priority}, IsCompleted: {IsCompleted}, CreatedAt: {CreatedAt}]";
        }
    }
    }