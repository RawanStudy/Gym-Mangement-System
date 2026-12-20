using Gym__Mangement_System.Context;
using Gym__Mangement_System.Entities;
using Gym__Mangement_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace Gym__Mangement_System.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _db;
       public MemberRepository(GymDbContext Db)
        {
            _db = Db;
        }

        

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
           return await _db.Members.AsNoTracking().ToListAsync(ct);

        }

       

        public async Task<Member> GetMemberByIdAsync(int id, CancellationToken ct = default)
        {
            var member = await _db.Members.FindAsync(id);
            return member;
        }
    }
}
