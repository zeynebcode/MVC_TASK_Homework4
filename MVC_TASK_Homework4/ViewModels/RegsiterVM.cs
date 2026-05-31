using System.ComponentModel.DataAnnotations;

namespace MVC_TASK_Homework4.ViewModels
{
    public record RegsiterVM
    {
        [Required(ErrorMessage ="Name is required")]
        [StringLength(40,ErrorMessage ="Name is too long")]
        [MinLength(2,ErrorMessage ="Name is too short")]
        public string Name { get; set; }

        [Required(ErrorMessage = "SurName is required")]
        [StringLength(40, ErrorMessage = "SurName is too long")]
        [MinLength(4, ErrorMessage = "SurName is too short")]
        public string SurName {  get; set; }
        [Required(ErrorMessage = "UserName is required")]
        [StringLength(40, ErrorMessage = "UserName is too long")]
        [MinLength(4, ErrorMessage = "UserName is too short")]
        public string UserName {  get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage ="Invalid email adress")]
        public string Email {  get; set; }
        [Required(ErrorMessage = "Password is required")]
        public string Password {  get; set; }
        [Required(ErrorMessage = "ComparePassword is required")]
        [Compare("Password",ErrorMessage ="Password can nor matched")]
        public string ComparePassword {  get; set; }
    }
}
