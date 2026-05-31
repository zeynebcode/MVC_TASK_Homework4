using MVC_TASK_Homework4.Models.Base;

namespace MVC_TASK_Homework4.Models
{
    public class Position:BaseEntity
    {
        public string Name {  get; set; }
        public List<Employee> Employees { get; set; }
    }
}
