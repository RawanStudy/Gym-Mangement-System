using Gym__Mangement_System.Context;
using Gym__Mangement_System.Entities;
using Gym__Mangement_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace Gym__Mangement_System.Repositories.Classes
{
    public class PlanRepositroy : IPlanRepository
    {
        private readonly GymDbContext _db;
        public PlanRepositroy(GymDbContext db)
        {
            _db = db;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
           return await _db.Plans.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
           return await _db.Plans.FindAsync(id, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _db.SaveChangesAsync(ct);
            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}
