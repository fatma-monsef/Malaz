using Malaz.BLL.Services.Interfaces;
using Malaz.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Malaz.PL.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IAuthService _authService;
    private readonly IHospitalRepository _hospitalRepository;

    public AdminController(IAuthService authService, IHospitalRepository hospitalRepository)
    {
        _authService = authService;
        _hospitalRepository = hospitalRepository;
    }

}