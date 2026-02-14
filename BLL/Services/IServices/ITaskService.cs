using BLL.Services.IServices.IBaseServices;
using Domain.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.IServices
{
    public interface ITaskService : ICRUDService<AppTask>
    {
    }
}
