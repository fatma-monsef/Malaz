using Malaz.DAL.Enums;

namespace Malaz.DAL.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public int? HospitalId { get; set; }
        public bool IsActive { get; set; } = true;

        public Hospital? Hospital { get; set; }
        public ICollection<Reservation> RequestedReservations { get; set; } = new List<Reservation>();
        public ICollection<Reservation> ConfirmedReservations { get; set; } = new List<Reservation>();
    }
}