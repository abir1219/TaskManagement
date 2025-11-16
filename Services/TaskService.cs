using System;
using System.Net;

namespace TaskManagement.Services
{
    public class TaskService
    {
        private readonly Repository<TaskItem> _repo;
        private readonly Logger _logger;

        private readonly string _dateFilePath;

        TaskService(Repository<TaskItem> repository, Logger logger, string dateFilePath)
        {
            _repo = repository;
            _logger = logger;
            _dateFilePath = dateFilePath;
        }

        public void AddTask(TaskItem taskItem)
        {
            ArgumentNullException.ThrowIfNull(taskItem);
            _repo.Add(taskItem);
            _logger.LogAsync($"Task added: {task.TaskId} - {task.Title}").Wait();
        }

        public IEnumerable<TaskItem> GetAll() => _repo.GetAll();

        public IEnumerable<TaskItem> GetByPriority(PriorityLevel priorityLevel)
        {
            return _repo.Find(t => t.priority == priority);
        }

        

    }
}