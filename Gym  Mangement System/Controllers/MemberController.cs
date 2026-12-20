using Gym__Mangement_System.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Gym__Mangement_System.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberServace _memberServace;

        public MemberController(IMemberServace memberServace)
        {
          _memberServace = memberServace;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
          var result= await _memberServace.GetAllMembersAsync(ct);
            return View(result);
        }
        public async Task<IActionResult> Details(int id,CancellationToken ct = default)
        {
         var result=await   _memberServace.GetMembersDetailsAsync(id, ct);
            if(result==null)
            { TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }
    }
}
