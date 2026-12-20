using Gym__Mangement_System.Repositories.Interfaces;
using Gym__Mangement_System.Services.Interfaces;
using Gym__Mangement_System.ViewModel.Members;

namespace Gym__Mangement_System.Services.Classes;

public class MemberServace : IMemberServace
{
    private readonly IMemberRepository _memberRepository;

    public MemberServace(IMemberRepository memberRepository)
    {
        _memberRepository = memberRepository;
    }
    public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
    {
       var Members= await _memberRepository.GetAllAsync(ct);
      var MemberViewModels=  Members.Select(x => new MemberViewModel(){
            Id=x.Id,
            MemberName=x.Name,
            Email=x.Email,
            Phone=x.Phone,
            Gender=x.Gender.ToString(),


        });
        return MemberViewModels;
    }

    
   public async Task<MemberDetailsViewModel> GetMembersDetailsAsync(int id, CancellationToken ct)
    {
      var member= await _memberRepository.GetMemberByIdAsync(id,ct);
        if (member == null) return null;

        var MemberViewModel = new MemberDetailsViewModel()
        {
            Id = member.Id,
            MemberName = member.Name,
            Phone = member.Phone,
            Email = member.Email,
            Gender = member.Gender.ToString(),
            DateOfBirth = member.DateOfBirth.ToString(),
            Address =$"{member.address.BuildingNumber} - {member.address.Street} - {member.address.City}"
        };
        return MemberViewModel;
    }
}
