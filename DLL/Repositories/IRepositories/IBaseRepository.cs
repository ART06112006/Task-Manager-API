using Domain.Models.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLL.Repositories.IRepositories
{
    public interface IBaseRepository<T> where T : class
    {
        Task<OperationDetailsModel> CreateAsync(T entity);
        Task<OperationDetailsModel> DeleteAsync(T entity);
        Task<OperationDetailsModel> UpdateAsync(T entity);
        IQueryable<T> GetQuery();
    }
}
