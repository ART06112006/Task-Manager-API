using Domain.Models.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.IServices.IBaseServices
{
    public interface ICRUDService<T> where T : class
    {
        Task<OperationDetailsModel> CreateAsync(T entity);
        Task<OperationDetailsModel> DeleteAsync(Guid id);
        Task<OperationDetailsModel> UpdateAsync(T entity);
        IQueryable<T> GetQuery();
    }
}
