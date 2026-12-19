using Gym__Mangement_System.Entities;
using System.Linq.Expressions;

namespace Gym__Mangement_System.Repositories.Interfaces
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct=default);
    }
}
