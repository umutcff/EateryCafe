using System.ComponentModel.DataAnnotations;

namespace ChefSim8.ViewModels.ChefViewModels
{
    public class ChefUpdateVM
    {
        public int Id { get; set; }

        [Required, MaxLength(256)]
        public string FullName { get; set; } = string.Empty;
        [MaxLength(512)]
        public string Description { get; set; } = string.Empty;
        [Required]
        public IFormFile Image { get; set; } = null!;
        [Required]
        public int DepartmentId { get; set; } 
    }
}
