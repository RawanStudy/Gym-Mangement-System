using Gym__Mangement_System.Services.Interfaces;
using Gym__Mangement_System.ViewModel.Members;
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
        [HttpGet]
        public async Task<IActionResult> Create()
        {
        
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel CreateMember, CancellationToken ct=default)
        {
            if (!ModelState.IsValid) return View(CreateMember);

          var result=await _memberServace.CreatMemberAsync(CreateMember, ct);
            if(!result)
            {
                ModelState.AddModelError(string.Empty, "Email or Phone already Exists");
                return View(CreateMember);
            }
            TempData["SuccessMessage"] = "Member Create Successfully";
          return RedirectToAction(nameof(Index));
        }
        
    }
}
