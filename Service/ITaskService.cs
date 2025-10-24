using TaskManager.Model;

namespace TaskManager.Service
{
    public interface ITaskService
    {
        TaskItem Add(string name, bool status);
        bool Delete(int id);
        IEnumerable<TaskItem> GetAll();
        TaskItem? ToggleTask(int id, bool status);
        TaskItem Update(int id, string title);
    }
}