using Microsoft.AspNetCore.Mvc;
using TaskManager.Model;
using TaskManager.Service;

namespace TaskManager.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TaskController : ControllerBase
    {
        // Use TaskModel instead of Task, and use new expression for array initialization
        private readonly ILogger<TaskController> _logger;
        private readonly ITaskService _taskService;

        public TaskController(ILogger<TaskController> logger, ITaskService taskService)
        {
            _logger = logger;
            _taskService = taskService;
        }

        [HttpGet(Name = "GetTasks")]
        public IEnumerable<TaskItem> Get()
        {
            // Return the Tasks array instead of unrelated WeatherForecast objects
            return _taskService.GetAll();
        }

        [HttpPost(Name = "AddTask")]
        public TaskItem Add(string name, bool status)
        {
            // Return the Tasks array instead of unrelated WeatherForecast objects
            return _taskService.Add(name, status);
        }

        [HttpPut("UpdateTask", Name = "UpdateTask")]
        public TaskItem? Update(int id, string title)
        {
            // Return the Tasks array instead of unrelated WeatherForecast objects
            return _taskService.Update(id, title);
        }

        [HttpDelete("DeleteTask")]
        public IActionResult Delete(int id)
        {
            // Return the Tasks array instead of unrelated WeatherForecast objects
            var deleted = _taskService.Delete(id);
            if (!deleted) return NotFound(); // if task with id doesn't exist
            return NoContent(); // 204 status
        }

        [HttpPut("ToggleTask", Name = "ToggleTask")]
        public TaskItem? ToggleTask(int id, bool status)
        {
            // Return the Tasks array instead of unrelated WeatherForecast objects
            return _taskService.ToggleTask(id, status);
        }
    }
}
