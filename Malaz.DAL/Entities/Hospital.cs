namespace Malaz.DAL.Entities
{
   public class Hospital
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public float Latitude { get; set; }
        public float Longitude { get; set; }
        public string Phone { get; set; }
        public bool IsActive { get; set; }

        public List<Department> Departments { get; set; } = new List<Department>();
    }
}
