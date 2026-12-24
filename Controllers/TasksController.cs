using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TASK_MANAGEMENT.dbContext;
using TASK_MANAGEMENT.Dtos;
using TASK_MANAGEMENT.models;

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
        public IActionResult GetByCriteria([FromQuery] SearchTaskDto Task)
        {
            var data = from task in _dbcontext.tasks
                       where ((Task.title == null || task.Title.ToUpper().Contains(Task.title.ToUpper())) &&
                       (Task.StatusId == null || Task.StatusId == task.StatusId))
                       select new TaskDto
                       {
                           Id = task.Id,
                           Title = task.Title,
                           Description = task.Description,
                           FromDate = task.FromDate,
                           ToDate = task.ToDate,
                           UserId = task.UserId,
                           StatusId = task.StatusId
                       };

            return Ok(data);
        }


        [HttpGet("{id:long}")]
        public IActionResult GetById(long id)
        {
            var task = _dbcontext.tasks.Select(x => new TaskDto
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                FromDate = x.FromDate,
                ToDate = x.ToDate,
                UserId = x.UserId,
                StatusId = x.StatusId
            }).FirstOrDefault(x=>x.Id==id);

            if (task == null)
            {
                return NotFound(new Exception("Task doesnt exists"));
            }

            return Ok(task);
        }

        [HttpPost]
        public IActionResult Add(AddTaskDto Newtask)
        {
            if (Newtask.ToDate < Newtask.FromDate)
            {
                return BadRequest(new Exception("toDate must be after fromDate"));
            }

            var validStatus = _dbcontext.Lookup.Any(x => x.Id == Newtask.StatusId);

            if (!validStatus)
            {
                return BadRequest(new Exception("Status is invalid"));
            }

            var task = new Tasks
            {
                Title=Newtask.Title,
                ToDate=Newtask.ToDate.Value,
                FromDate=Newtask.FromDate.Value,
                Description=Newtask.Description,
                StatusId=Newtask.StatusId.Value,
                UserId=Newtask.UserId.Value,
            };

            _dbcontext.tasks.Add(task);
            _dbcontext.SaveChanges();
            return Ok(task.Id);
        }

        [HttpPut("{id:long}")]
        public IActionResult Update(long id ,UpdateTaskDto update)
        {
            var task = _dbcontext.tasks.FirstOrDefault(x => x.Id == id);

            if (task == null)
            {
                return NotFound(new Exception("Task doesnt exists"));
            }

            if (update.ToDate < update.FromDate)
            {
                return BadRequest(new Exception("toDate must be after fromDate"));
            }

            var validStatus = _dbcontext.Lookup.Any(x => x.Id == update.StatusId);

            if (!validStatus)
            {
                return BadRequest(new Exception("Status is invalid"));
            }



            task.Description = update.Description;
            task.FromDate = update.FromDate.Value;
            task.Title = update.Title;
            task.ToDate = update.ToDate.Value;
            task.StatusId = update.StatusId.Value;
            _dbcontext.SaveChanges();

            return Ok(task.Id);
        }

        [HttpDelete("{id:long}")]
        public IActionResult Delete(long id)
        {
            var task = _dbcontext.tasks.FirstOrDefault(x => x.Id == id);
            if (task==null)
            {
               return NotFound(new Exception("Task doesnt exists"));
            }

            _dbcontext.tasks.Remove(task);
            _dbcontext.SaveChanges();

            return Ok(task);
        }

    }
}
