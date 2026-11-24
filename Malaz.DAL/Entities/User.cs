
namespace Malaz.DAL.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public int? HospitalId { get; set; }

        public Hospital Hospital { get; set; }
        public List<SosRequest> SosRequests { get; set; } = new List<SosRequest>();
        public List<Reservation> Reservations { get; set; } = new List<Reservation>();
        public List<Notification> Notifications { get; set; } = new List<Notification>();
    }
}
