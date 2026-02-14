using BLL.Services.IServices;
using DLL.Repositories.IRepositories;
using Domain.Models.DBModels;
using Domain.Models.Responses;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class TaskService : ITaskService
    {
        private readonly IBaseRepository<AppTask> _repository;
        private readonly ILogger<TaskService> _logger;
        public TaskService(IBaseRepository<AppTask> repository, ILogger<TaskService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<OperationDetailsModel> CreateAsync(AppTask entity) => await _repository.CreateAsync(entity);

        public async Task<OperationDetailsModel> DeleteAsync(Guid id)
        {
            try
            {
                var entity = await _repository.GetQuery().FirstOrDefaultAsync(x => x.Id == id);
                return await _repository.DeleteAsync(entity);
            }
            catch(Exception ex)
            {
                _logger.LogError($"Entity of type <AppTask> with Id = {id} was not deleted");
                return new OperationDetailsModel { IsError = true, Message = ex.Message };
            }
        }

        public IQueryable<AppTask> GetQuery() => _repository.GetQuery();

        public async Task<OperationDetailsModel> UpdateAsync(AppTask entity) => await _repository.UpdateAsync(entity);
    }
}
