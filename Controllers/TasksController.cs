using Microsoft.AspNetCore.Mvc;
using TASK_MANAGEMENT.dbContext;
using TASK_MANAGEMENT.Dtos;

namespace TASK_MANAGEMENT.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TasksController : ControllerBase
    {
       private readonly TaskManagementContexts _dbcontext;
        public TasksController(TaskManagementContexts dbcontext)
        {
            _dbcontext = dbcontext;
        }

        [HttpGet]
        public IActionResult GetByCriteria([FromQuery]SearchTaskDto Task)
        {
            var data = from task in _dbcontext.tasks
                       where ((Task.title==null || task.Title.ToUpper().Contains(Task.title.ToUpper())) && 
                       (Task.StatusId==null || Task.StatusId==task.StatusId))
                       select new TaskDto
                       {
                           Id = task.Id,
                           Title=task.Title,
                           Description=task.Description,
                           FromDate=task.FromDate,
                           ToDate=task.ToDate,
                           UserId=task.UserId,
                           StatusId=task.StatusId
                       };

            return Ok(data);
        }
    }
}
