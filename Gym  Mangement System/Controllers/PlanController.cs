using Gym__Mangement_System.Context;
using Gym__Mangement_System.Entities;
using Gym__Mangement_System.Repositories.Classes;
using Gym__Mangement_System.Repositories.Interfaces;
using Gym__Mangement_System.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing.Matching;
using Microsoft.EntityFrameworkCore;

namespace Gym__Mangement_System.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository; 
        private readonly IMemberShipRepository _MS; 
        public PlanController(IPlanRepository planRepository,IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _MS = memberShipRepository;
        }
        //public PlanController([FromKeyedServices("Repo")] IPlanRepository planRepository)
        //{
        //    _planRepository= planRepository;
        //}
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var Plans = await _planRepository.GetAllAsync(ct);

            var planViewModels = Plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays= p.DurationDays,
                IsActive= p.IsActive,
                Price   = p.Price,

            });


            return View(planViewModels);
        }



        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct = default)
        {
           var Plans= await _planRepository.GetByIdAsync(id,ct);
            if(Plans is null ||!Plans .IsActive)
            {
                TempData["ErrorMessage"] = "This plan can't be Updated";
                return RedirectToAction(nameof(Index));
            }
         var flag = await  _MS .AnyAsync(x => x.PlanId == id&& x.EndDate > DateTime.Now,ct);
            if (flag)
            {
                // ToDo: show Error Message  

                TempData["ErrorMessage"] = "This plan can't be Updated"; 
                return RedirectToAction(nameof(Index));
            }
            var PlanViewModel = new EditPlanViewModel()
            {
                PlanName = Plans.Name,
                Description= Plans.Description,
                DurationDays= Plans.DurationDays,   
                Price=Plans.Price,
               
            };

            return View(PlanViewModel);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async  Task  <IActionResult> Edit(int id,EditPlanViewModel plan, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(plan);
            var Plans = await _planRepository.GetByIdAsync(id, ct);
            if (Plans is null || !Plans.IsActive)
            {
                TempData["ErrorMessage"] = "This plan can't be Updated";
                return RedirectToAction(nameof(Index));
            }
            var flag = await _MS.AnyAsync(x => x.PlanId == id && x.EndDate > DateTime.Now, ct);
            if (flag)
            {
                TempData["ErrorMessage"] = "This plan can't be Updated";
                return RedirectToAction(nameof(Index));
            }
          Plans.Price=plan.Price;
            Plans.Description = plan.Description;
            Plans.DurationDays=plan.DurationDays;   
            Plans.UpdateAt=DateTime.Now;

          var result= await _planRepository.UpdateAsync(ct);
            if (result > 0)
            {
                TempData["SuccesMassage"] = "This plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed To Edit Plan!");
                return View(plan);
            }
        }
    }
}
