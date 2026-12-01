using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Malaz.PL.Controllers;

[Authorize(Roles = "Receptionist")]
public class ReceptionController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}