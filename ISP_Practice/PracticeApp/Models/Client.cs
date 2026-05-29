namespace PracticeApp.Models
{
    public class Client
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Address { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public string ContractNumber { get; set; } = "";
        public DateTime ContractDate { get; set; }
        public bool IsActive { get; set; }
    }
}
