using Gym__Mangement_System.ViewModel.Members;

namespace Gym__Mangement_System.Services.Interfaces
{
    public interface IMemberServace
    {
      Task <IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct =default);
      Task <MemberDetailsViewModel> GetMembersDetailsAsync(int id,CancellationToken ct = default);
        Task<bool> CreatMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default);
    }
}
