using Malaz.BLL.Services;
using Malaz.DAL.Context;
using Malaz.DAL.Enums;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Malaz.PL.Controllers
{
    public class HomeController : Controller
    {
        
        public IActionResult Index()
        {
            return View();
        }



    }
}
