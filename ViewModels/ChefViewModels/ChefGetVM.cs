using System.ComponentModel.DataAnnotations;

namespace ChefSim8.ViewModels.ChefViewModels
{
    public class ChefGetVM
    {
        
        public int Id { get; set; }
       
        public string FullName { get; set; } = string.Empty;
        
        public string Description { get; set; } = string.Empty;
        
        public string ImagePath { get; set; } = string.Empty;
        
        public string DepartmentName { get; set; } = string.Empty;
    }
}
