using DLL.Context;
using DLL.Repositories.IRepositories;
using Domain.Models.DBModels.BaseModels;
using Domain.Models.Responses;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLL.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        private DbSet<T> entities;
        protected DbSet<T> Entities => this.entities ?? _dbContext.Set<T>();

        protected ApplicationDbContext _dbContext;

        protected readonly ILogger<BaseRepository<T>> _logger;

        public BaseRepository(ApplicationDbContext dbContext, ILogger<BaseRepository<T>> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public IQueryable<T> GetQuery() => Entities.AsQueryable();

        public virtual async Task<OperationDetailsModel> CreateAsync(T entity)
        {
            try
            {
                await _dbContext.Set<T>().AddAsync(entity);
                await _dbContext.SaveChangesAsync();

                return new OperationDetailsModel { IsError = false };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Entity of type <{typeof(T)}> with Id = {entity.Id} was not created");
                return new OperationDetailsModel { IsError = true, Message = ex.Message };
            }
        }

        public virtual async Task<OperationDetailsModel> DeleteAsync(T entity)
        {
            try
            {
                _dbContext.Set<T>().Remove(entity);
                await _dbContext.SaveChangesAsync();

                return new OperationDetailsModel { IsError = false };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Entity of type <{typeof(T)}> with Id = {entity.Id} was not deleted");
                return new OperationDetailsModel { IsError = true, Message = ex.Message };
            }
        }

        public virtual async Task<OperationDetailsModel> UpdateAsync(T entity)
        {
            try
            {
                var dbEntity = await _dbContext.Set<T>().FindAsync(entity.Id);
                if (dbEntity == null)
                {
                    _logger.LogError($"Entity of type {typeof(T)} with Id = {entity.Id} not found");
                    return new OperationDetailsModel { IsError = true, Message = $"Entity of type {typeof(T)} with Id = {entity.Id} not found" };
                }

                _dbContext.Entry(dbEntity).CurrentValues.SetValues(entity);
                await _dbContext.SaveChangesAsync();

                return new OperationDetailsModel { IsError = false };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Entity of type <{typeof(T)}> with Id = {entity.Id} was not updated");
                return new OperationDetailsModel { IsError = true, Message = ex.Message };
            }
        }
    }
}
