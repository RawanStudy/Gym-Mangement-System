using Gym__Mangement_System.Entities;

namespace Gym__Mangement_System.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member> GetMemberByIdAsync(int id, CancellationToken ct = default);

    }
}