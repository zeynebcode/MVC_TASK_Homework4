using Microsoft.AspNetCore.Identity;

namespace MVC_TASK_Homework4.Models
{
    public class AppUser:IdentityUser
    {
        public string Name {  get; set; }
        public string SurName {  get; set; }
        public bool IsDeleted {  get; set; }
        public bool IsAdmin {  get; set; }
    }
}
