using Malaz.BLL.ViewModels;
using Malaz.DAL.Repositories.Interfaces;

namespace Malaz.BLL.Services
{
    public class HospitalSearchService
    {
        private readonly IHospitalRepository _hospitalRepo;

        public HospitalSearchService(IHospitalRepository hospitalRepo)
        {
            _hospitalRepo = hospitalRepo;
        }

        public List<HospitalSearchResultVM> SearchAvailableHospitals(
            float userLat,
            float userLng,
            string? departmentName = null)
        {
            var hospitals = _hospitalRepo.GetActiveHospitalsWithDepartmentsAndBeds();
            var results = new List<HospitalSearchResultVM>();

         
            foreach (var hospital in hospitals)
            {
           
                var targetDepartments = string.IsNullOrWhiteSpace(departmentName)
                    ? hospital.Departments
                    : hospital.Departments.Where(d => d.Name == departmentName);

               
                int availableBedsCount = targetDepartments
                    .SelectMany(d => d.Beds)
                    .Count(b => b.Status == "Available");

              
                if (availableBedsCount == 0)
                    continue;

                
                double distanceKm = CalculateDistanceKm(
                    userLat,
                    userLng,
                    hospital.Latitude,
                    hospital.Longitude);

                results.Add(new HospitalSearchResultVM
                {
                    HospitalId = hospital.Id,
                    HospitalName = hospital.Name,
                    Address = hospital.Address,
                    Phone = hospital.Phone,
                    Latitude = hospital.Latitude,
                    Longitude = hospital.Longitude,
                    DistanceKm = Math.Round(distanceKm, 2),
                    AvailableBedsCount = availableBedsCount
                });
            }

          
            return results
                .OrderBy(r => r.DistanceKm)
                .ToList();
        }

        private double CalculateDistanceKm(float lat1, float lon1, float lat2, float lon2)
        {
            const double earthRadiusKm = 6371.0;

            double dLat = DegreesToRadians(lat2 - lat1);
            double dLon = DegreesToRadians(lon2 - lon1);

            double rLat1 = DegreesToRadians(lat1);
            double rLat2 = DegreesToRadians(lat2);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(rLat1) * Math.Cos(rLat2) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return earthRadiusKm * c;
        }

        private double DegreesToRadians(double degrees)
        {
            return degrees * (Math.PI / 180.0);
        }

    }
}
