using DLL.Context;
using Domain.Models.DBModels;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLL.Repositories
{
    public class TaskRepository : BaseRepository<AppTask>
    {
        public TaskRepository(ApplicationDbContext context, ILogger<BaseRepository<AppTask>> logger) : base(context, logger) { }   
    }
}
