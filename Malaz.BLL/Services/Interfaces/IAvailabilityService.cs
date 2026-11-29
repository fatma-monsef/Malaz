using Malaz.BLL.DTOs;
using Malaz.DAL.Enums;

namespace Malaz.BLL.Services.Interfaces;

public interface IAvailabilityService
{
    Task<List<AvailableHospitalDto>> SearchAvailableHospitalsAsync(
        int departmentId,
        BedType bedType,
        double userLat,
        double userLng,
        int? hospitalTypeId = null,
        double averageSpeedKmPerHour = 40.0);
}