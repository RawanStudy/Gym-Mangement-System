using Gym__Mangement_System.ViewModel.Plans;

namespace Gym__Mangement_System.Services.Interfaces;

public interface IPlanServace
{
    Task<IEnumerable<PlanViewModel>> GetllPlansAsync(CancellationToken ct = default);
    Task<EditPlanViewModel> GetPlanToUpdateAsync(int id,CancellationToken ct = default);
    Task<bool> UpdatePlanAsync (int  id,EditPlanViewModel ViewModel,CancellationToken ct=default);
    Task<bool> ToggleActivationAsync(int id, CancellationToken ct=default)  ;
}
