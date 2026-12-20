using Gym__Mangement_System.Context;
using Gym__Mangement_System.Entities;
using Gym__Mangement_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System.Linq.Expressions;

namespace Gym__Mangement_System.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _db;
       public MemberRepository(GymDbContext Db)
        {
            _db = Db;
        }

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            _db.Members.Add(member);
          return await   SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
           return await _db.Members.AnyAsync(predicate, ct);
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
        private async Task<int> SaveAsync (CancellationToken ct=default)
        {
            try
            {
                return await _db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                            Console.WriteLine(ex.Message);
                throw;
            }
        }
    }
}
