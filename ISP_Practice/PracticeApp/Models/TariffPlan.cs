namespace PracticeApp.Models
{
    public class TariffPlan
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public int Speed { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
    }
}
