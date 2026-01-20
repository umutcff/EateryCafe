using System.ComponentModel.DataAnnotations;

namespace ChefSim8.ViewModels.DepartmentViewModels
{
    public class DepartmentUpdateVM
    {

        [Required]
        public int Id { get; set; }
        [Required, MaxLength(128)]
        public string Name { get; set; } = string.Empty;
    }
}
