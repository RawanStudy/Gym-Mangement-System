using Gym__Mangement_System.Entities;
using Gym__Mangement_System.Repositories.Classes;
using Gym__Mangement_System.Repositories.Interfaces;
using Gym__Mangement_System.Services.Interfaces;
using Gym__Mangement_System.ViewModel.Plans;

namespace Gym__Mangement_System.Services.Classes
{
    public class PlanServace : IPlanServace
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _MS;

        public PlanServace(IPlanRepository PR, IMemberShipRepository MSR)
        {
            _planRepository = PR;
            _MS = MSR;
        }

       

        public async Task<IEnumerable<PlanViewModel>> GetllPlansAsync(CancellationToken ct = default)
        {
            var Plans = await  _planRepository.GetAllAsync(ct);

            var planViewModels = Plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Price = p.Price,

            });
            return planViewModels;
        }

        public async Task<EditPlanViewModel> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var Plans = await _planRepository.GetByIdAsync(id, ct);
            if (Plans is null || !Plans.IsActive)
            {
                return null;
            }
            var flag = await _MS.AnyAsync(x => x.PlanId == id && x.EndDate > DateTime.Now, ct);
            if (flag)
            {
                return null;


            }
            //Mapping Model=> ViewModel
            var PlanViewModel = new EditPlanViewModel()
            {
                PlanName = Plans.Name,
                Description = Plans.Description,
                DurationDays = Plans.DurationDays,
                Price = Plans.Price,

            };
            return PlanViewModel;
 
        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {

            var Plans = await  _planRepository.GetByIdAsync(id, ct);
            if (Plans is null )
            {
                return false;
            }
            var flag = await _MS.AnyAsync(x => x.PlanId == id && x.EndDate > DateTime.Now, ct);
            if (flag)
            {
                return false;


            }
            Plans.IsActive = !Plans.IsActive;
            Plans.UpdateAt= DateTime.Now;
           return await _planRepository.UpdateAsync(ct)>0;
            
        }

        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel ViewModel, CancellationToken ct = default)
        {

            var Plans = await _planRepository.GetByIdAsync(id, ct);
            if (Plans is null || !Plans.IsActive)
            {
                return false;
            }
            var flag = await _MS.AnyAsync(x => x.PlanId == id && x.EndDate > DateTime.Now, ct);
            if (flag)
            {
                return false;


            }
            //Mapping Model=> ViewModel


            Plans.Name = ViewModel.PlanName;
            Plans.Description = ViewModel.Description;
            Plans.DurationDays = ViewModel.DurationDays;
            Plans.Price = ViewModel.Price;
            Plans.UpdateAt= DateTime.Now;

          var result= await _planRepository.UpdateAsync(ct);
            if(result > 0 ) return true;
            return false;
        }

    }
}
