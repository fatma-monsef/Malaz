using Malaz.DAL.Context;
using Malaz.DAL.Entities;
using Malaz.DAL.Repositories.Interfaces;


namespace Malaz.DAL.Repositories.Classes
{
    public class ReservationRepository : GenericRepository<Reservation>, IReservationRepository
    {
        public ReservationRepository(AppDbContext context) : base(context)
        {
        }
        public IEnumerable<Reservation> GetReservationsByUserId(int userId)
        {
            return context.Reservations
                .Where(r => r.UserId == userId)
                .ToList();
        }

        public IEnumerable<Reservation> GetReservationsByBedId(int bedId)
        {
            return context.Reservations
                .Where(r => r.BedId == bedId)
                .ToList();
        }

        public Reservation? GetByOtpCode(string otpCode)
        {
            return context.Reservations
                .FirstOrDefault(r => r.OtpCode == otpCode);
        }

        public IEnumerable<Reservation> GetExpiredPendingReservations(DateTime currentTime)
        {
            return context.Reservations
                .Where(r => r.Status == "Pending" && r.ExpiresAt <= currentTime)
                .ToList();
        }
    }
}
