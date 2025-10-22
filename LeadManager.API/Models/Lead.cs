namespace LeadManager.API.Models
{
    public class Lead
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Suburb { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }        
        public string Status { get; set; } = "Invited";
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime DateCreated { get; set; } = DateTime.Now;
        public string JobId { get; set; } = Guid.NewGuid().ToString().Substring(0, 8);
    }
}
