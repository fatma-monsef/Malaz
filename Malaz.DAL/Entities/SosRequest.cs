
namespace Malaz.DAL.Entities
{
    public class SosRequest
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public float Latitude { get; set; }
        public float Longitude { get; set; }
        public string CaseType { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }

        public User User { get; set; }
        public List<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
