namespace Malaz.BLL.ViewModels
{
    public class HospitalSearchResultVM
    {
        public int HospitalId { get; set; }
        public string HospitalName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public float Latitude { get; set; }
        public float Longitude { get; set; }
        public double DistanceKm { get; set; }
        public int AvailableBedsCount { get; set; }
    }
}
