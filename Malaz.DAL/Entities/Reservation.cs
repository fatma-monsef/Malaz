
namespace Malaz.DAL.Entities
{
    public class Reservation
    {
        public int Id { get; set; }
        public int BedId { get; set; }
        public int UserId { get; set; }
        public int? SosRequestId { get; set; }
        public string OtpCode { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string Status { get; set; }

        public Bed Bed { get; set; }
        public User User { get; set; }
        public SosRequest SosRequest { get; set; }
        public List<Notification> Notifications { get; set; } = new List<Notification>();
    }
}
