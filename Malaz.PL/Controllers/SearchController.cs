using Malaz.BLL.Services;
using Malaz.BLL.ViewModels;
using Malaz.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Malaz.PL.Controllers
{
  
        public class SearchController : Controller
        {
            private readonly HospitalSearchService _searchService;
            private readonly IDepartmentRepository _departmentRepo;

            public SearchController(
                HospitalSearchService searchService,
                IDepartmentRepository departmentRepo)
            {
                _searchService = searchService;
                _departmentRepo = departmentRepo;
            }

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.Departments = GetDepartmentSelectList();
            return View(new List<HospitalSearchResultVM>());
        }

        [HttpPost]
        public IActionResult Index(float userLat, float userLng, string? departmentName)
        {
            ViewBag.Departments = GetDepartmentSelectList(departmentName);

            if (userLat == 0 && userLng == 0)
            {
                ModelState.AddModelError(string.Empty, "Location access is not enabled. Please enable location services to search for nearby hospitals.");
                return View(new List<HospitalSearchResultVM>());
            }

            var results = _searchService.SearchAvailableHospitals(userLat, userLng, departmentName);
            return View(results);
        }

        private SelectList GetDepartmentSelectList(string? selectedDepartment = null)
        {
            var departments = _departmentRepo.GetDistinctDepartmentNames();
            return new SelectList(departments, selectedDepartment);
        }
    }
}
