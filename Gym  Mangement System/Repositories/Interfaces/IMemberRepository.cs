using Gym__Mangement_System.Entities;
using System.Linq.Expressions;

namespace Gym__Mangement_System.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member> GetMemberByIdAsync(int id, CancellationToken ct = default);
        Task<int > AddAsync (Member member,CancellationToken ct =default   );
        Task<bool> AnyAsync(Expression<Func<Member,bool>> predicate,CancellationToken ct = default );
    }
}