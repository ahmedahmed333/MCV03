namespace MCV03.Controllers;
using MCV03.Repositories;
using MCV03.Repositories.contract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

    public class PlanController : Controller
{
    //private GymDbContext dbContext = new GymDbContext(); 

    //private PlanRepository planRepository = new PlanRepository();

    private IPlanRepository planRepository = new PlanRepository();

    public async Task<IActionResult> Index(CancellationToken ct = default)
    {
        var plans = await planRepository.GetAllAsync();

        return View(plans);
    }
}



