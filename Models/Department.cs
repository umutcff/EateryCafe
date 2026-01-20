namespace ChefSim8.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<Chef> Chefs { get; set; } = null!;
    }
}
