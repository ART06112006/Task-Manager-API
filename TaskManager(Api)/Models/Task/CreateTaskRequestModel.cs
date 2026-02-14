namespace TaskManager_Api_.Models.Task
{
    public class CreateTaskRequestModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public Domain.Models.DBModels.TaskStatus Status { get; set; }
    }
}
