using Malaz.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Malaz.DAL.Repositories.Interfaces
{
    public interface IReservationRepository : IGenericRepository<Reservation>
    {
        IEnumerable<Reservation> GetReservationsByUserId(int userId);
        IEnumerable<Reservation> GetReservationsByBedId(int bedId);
        Reservation? GetByOtpCode(string otpCode);
        IEnumerable<Reservation> GetExpiredPendingReservations(DateTime currentTime);
    }
}
