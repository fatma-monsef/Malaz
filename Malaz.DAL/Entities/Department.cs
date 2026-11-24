
namespace Malaz.DAL.Entities
{
    public class Department
    {
        public int Id { get; set; }
        public int HospitalId { get; set; }
        public string Name { get; set; }

        public Hospital Hospital { get; set; }
        public List<Bed> Beds { get; set; } = new List<Bed>();
    }
}
