using System.ComponentModel.DataAnnotations;

namespace MVC_TASK_Homework4.Areas.ViewModels.Positions
{
    public record UpdatePositionVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(40, ErrorMessage = "Name is too long")]
        [MinLength(2, ErrorMessage = "Name is too short")]
        public string Name { get; set; }
    }
}
