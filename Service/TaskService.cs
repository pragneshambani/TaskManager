using Microsoft.EntityFrameworkCore;
using TaskManager.Model;
using TaskManager.Repository;

namespace TaskManager.Service
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _context;

        public TaskService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<TaskItem>  GetAll()
        {
            return _context.Tasks.AsNoTracking().ToList();
        }

        public TaskItem Add(string title, bool status)
        {
            TaskItem taskItem = new TaskItem
            {
                Title = title,
                IsComplete = status
            };
            _context.Tasks.Add(taskItem);
            _context.SaveChanges();
            return taskItem;
        }

        public TaskItem? Update(int id, string title)
        {
            var taskItem = _context.Tasks.FirstOrDefault(t => t.Id == id);
            if (taskItem != null)
            {
                taskItem.Title = title;
                _context.SaveChanges();
            }
            return taskItem;
        }

        public TaskItem? ToggleTask(int id, bool status)
        {
            var taskItem = _context.Tasks.FirstOrDefault(t => t.Id == id);
            if (taskItem != null)
            {
                taskItem.IsComplete = status;
                _context.SaveChanges();
            }
            return taskItem;
        }

        public bool Delete(int id)
        {
            var taskItem = _context.Tasks.FirstOrDefault(t => t.Id == id);
            if (taskItem != null)
            {
                _context.Tasks.Remove(taskItem);
                _context.SaveChanges();
                return true;
            }
            return false;
        }
    }
}
