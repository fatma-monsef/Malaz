using Malaz.BLL.ViewModels.HospitalViewModel;
using Malaz.DAL.Context;
using Malaz.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Malaz.PL.Controllers
{
    public class HospitalsController : Controller
    {
        private readonly IHospitalRepository hospitalRepo;
        public HospitalsController(IHospitalRepository hospitalRepo)
        {
            this.hospitalRepo = hospitalRepo;
        }
        public IActionResult Index()
        {
            var hospitals = hospitalRepo.Query().Select(h => new HospitalListItemViewModel
            {
                Id = h.Id,
                Name = h.Name,
                Address = h.Address,
                Phone = h.Phone,
                IsActive = h.IsActive
            }).ToList();
            return View(hospitals);
        }

        public IActionResult Details(int id)
        {
            var hospital = hospitalRepo.GetById(id);
            if (hospital == null)
            {
                return NotFound();
            }
            return View(hospital);
        }
    }
}
