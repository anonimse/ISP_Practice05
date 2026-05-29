namespace PracticeApp.Models
{
    public class Service
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; } = "";
        public int TariffPlanId { get; set; }
        public string TariffPlanName { get; set; } = "";
        public DateTime ConnectionDate { get; set; }
        public DateTime? DisconnectionDate { get; set; }
        public bool IsActive { get; set; }
    }
}
