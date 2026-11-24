
namespace Malaz.DAL.Entities
{
    public class Bed
    {
        public int Id { get; set; }
        public int DepartmentId { get; set; }
        public string BedNumber { get; set; }
        public string Status { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Department Department { get; set; }
        public List<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
