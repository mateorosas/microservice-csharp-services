namespace MassiveCustomCcc.Domain.Entities
{
    public class Notifications
    {
        public string Name { get; set; }
        public string Phone { get; set; }
        public string ProcessId { get; set; }
        public string Cai { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public int Code { get; set; }
        public string? Message { get; set; }
        public DateTime NotifiedAt { get; set; }
    }
}
