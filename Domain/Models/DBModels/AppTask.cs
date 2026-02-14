using Domain.Models.DBModels.BaseModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.DBModels
{
    public enum TaskStatus
    {
        New,
        InProcess,
        Done
    }

    public class AppTask : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public TaskStatus Status { get; set; }
    }
}
