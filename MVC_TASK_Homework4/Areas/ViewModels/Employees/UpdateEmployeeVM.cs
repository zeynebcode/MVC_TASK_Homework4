using System.ComponentModel.DataAnnotations;

namespace MVC_TASK_Homework4.Areas.ViewModels.Employees
{
    public record UpdateEmployeeVM
    {
        public int Id {  get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(40, ErrorMessage = "Name is too long")]
        [MinLength(2, ErrorMessage = "Name is too short")]
        public string Name { get; set; }
        [Required(ErrorMessage = "SurName is required")]
        [StringLength(50, ErrorMessage = "SurName is too long")]
        [MinLength(2, ErrorMessage = "SurName is too short")]
        public string SurName { get; set; }
        [Required(ErrorMessage = "Description is required")]
        [StringLength(100, ErrorMessage = "Description is too long")]
        [MinLength(2, ErrorMessage = "Description is too short")]

        public string Description { get; set; }
        [Required(ErrorMessage = "Position is required")]
        public int PositionId { get; set; }
        public string? ImageUrl { get; set; }
        public IFormFile ImageFile { get; set; }
    }
}
