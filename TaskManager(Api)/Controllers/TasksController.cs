using BLL.Services.IServices;
using Domain.Models.DBModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager_Api_.Models.Task;

namespace TaskManager_Api_.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpPost("create")]
        public async Task<JsonResult> Create(CreateTaskRequestModel model)
        {
            var task = new AppTask
            {
                Name = model.Name,
                Description = model.Description,
                Status = model.Status
            };

            return new JsonResult(await _taskService.CreateAsync(task));
        }

        [HttpGet("get")]
        public async Task<JsonResult> Get() => new JsonResult(await _taskService.GetQuery().ToListAsync());

        [HttpPost("delete")]
        public async Task<JsonResult> Delete(DeleteTaskRequestModel model) => new JsonResult(await _taskService.DeleteAsync(model.Id));

        [HttpPost("update")]
        public async Task<JsonResult> Update(UpdateTaskRequestModel model)
        {
            var task = new AppTask
            {
                Id = model.Id,
                Name = model.Name,
                Description = model.Description,
                Status = model.Status
            };

            return new JsonResult(await _taskService.UpdateAsync(task));
        }
    }
}
