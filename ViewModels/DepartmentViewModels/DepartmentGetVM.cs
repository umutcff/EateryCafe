using System.ComponentModel.DataAnnotations;

namespace ChefSim8.ViewModels.DepartmentViewModels
{
    public class DepartmentGetVM
    {
        public int Id {  get; set; }
    
        public string Name { get; set; } = string.Empty;
    }
}
