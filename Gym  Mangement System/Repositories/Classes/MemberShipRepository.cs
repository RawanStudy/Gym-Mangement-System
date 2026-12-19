using Gym__Mangement_System.Context;
using Gym__Mangement_System.Entities;
using Gym__Mangement_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym__Mangement_System.Repositories.Classes
{
    public class MemberShipRepository : IMemberShipRepository
    {
        public readonly GymDbContext db;
            public MemberShipRepository(GymDbContext _db) { db = _db; }
       
       
        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default)
        {
           return await db.MembersShip.AnyAsync(predicate, ct);
        }
    }

}
