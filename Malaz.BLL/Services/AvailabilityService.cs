using Malaz.BLL.DTOs;
using Malaz.DAL.Enums;
using Malaz.DAL.Repositories.Interfaces;

namespace Malaz.BLL.Services
{
    public class AvailabilityService
    {
        private readonly IHospitalRepository _hospitalRepo;
        private readonly IBedRepository _bedRepo;

        public AvailabilityService(
            IHospitalRepository hospitalRepo,
            IBedRepository bedRepo)
        {
            _hospitalRepo = hospitalRepo;
            _bedRepo = bedRepo;
        }

        public async Task<List<AvailableHospitalDto>> SearchAvailableHospitalsAsync(
            int departmentId,
            BedType bedType,
            double userLat,
            double userLng,
            int? hospitalTypeId = null,
            double averageSpeedKmPerHour = 40.0)
        {
            var hospitals = await _hospitalRepo.GetActiveHospitalsAsync(hospitalTypeId);

            var availableBeds = await _bedRepo.GetAvailableBedsAsync(departmentId, bedType);

            var bedCountsByHospital = availableBeds
                .GroupBy(b => b.Department.HospitalId)
                .ToDictionary(g => g.Key, g => g.Count());

            var result = new List<AvailableHospitalDto>();

            foreach (var hospital in hospitals)
            {
                if (!bedCountsByHospital.TryGetValue(hospital.Id, out int availableCount) || availableCount <= 0)
                {
                    continue;
                }

                double distanceKm = CalculateDistanceKm(userLat, userLng, hospital.Latitude, hospital.Longitude);
                int estimatedMinutes = (int)Math.Ceiling((distanceKm / averageSpeedKmPerHour) * 60.0);

                if (estimatedMinutes > hospital.MaxArrivalMinutes)
                {
                    continue;
                }

                result.Add(new AvailableHospitalDto
                {
                    HospitalId = hospital.Id,
                    HospitalName = hospital.Name,
                    HospitalTypeName = hospital.HospitalType.Name,
                    Address = hospital.Address,
                    AvailableBedsCount = availableCount,
                    DistanceKm = Math.Round(distanceKm, 2),
                    EstimatedArrivalMinutes = estimatedMinutes
                });
            }

            return result
                .OrderBy(r => r.EstimatedArrivalMinutes)
                .ThenBy(r => r.DistanceKm)
                .ToList();
        }

        private static double CalculateDistanceKm(double lat1, double lon1, double lat2, double lon2)
        {
            const double earthRadiusKm = 6371.0;

            double dLat = DegreesToRadians(lat2 - lat1);
            double dLon = DegreesToRadians(lon2 - lon1);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return earthRadiusKm * c;
        }

        private static double DegreesToRadians(double degrees) => degrees * Math.PI / 180.0;
    }
}