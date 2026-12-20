using Gym__Mangement_System.Context;
using Gym__Mangement_System.Entities;
using Gym__Mangement_System.Repositories.Classes;
using Gym__Mangement_System.Repositories.Interfaces;
using Gym__Mangement_System.Services.Interfaces;
using Gym__Mangement_System.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing.Matching;
using Microsoft.EntityFrameworkCore;

namespace Gym__Mangement_System.Controllers;

public class PlanController : Controller
{

    private readonly IPlanServace _planServace;
    public PlanController(IPlanServace planServace)
    {
        _planServace = planServace;
    }
    //public PlanController([FromKeyedServices("Repo")] IPlanRepository planRepository)
    //{
    //    _planRepository= planRepository;
    //}
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct = default)
    {
        var PlanViewModels=await _planServace.GetllPlansAsync(ct);
        return View(PlanViewModels);
    }



    [HttpGet]
    public async Task<IActionResult> Edit(int id,CancellationToken ct = default)
    {
        var PlanviewModel=await _planServace.GetPlanToUpdateAsync(id,ct);
        if (PlanviewModel == null)
        {
            TempData["ErrorMessage"] = "This plan can't be Updated";
            return RedirectToAction(nameof(Index));
        }
         return View(PlanviewModel);
    }







    [ValidateAntiForgeryToken]
    [HttpPost]
    public async  Task  <IActionResult> Edit(int id,EditPlanViewModel plan, CancellationToken ct)
    {

       if(!ModelState.IsValid) return View(plan);
      var result=await _planServace.UpdatePlanAsync(id, plan, ct);
        if(result)
        {
            TempData["SuccesMassage"] = "Plan Updated Successfully";
            return RedirectToAction(nameof(Index));
        }
        else
        {
            ModelState.AddModelError(string.Empty, "Plan Failed To Updated!");
            return View(plan);
        }
    }
}