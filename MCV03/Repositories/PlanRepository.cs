using MCV03.Data;
using MCV03.Entities;
using MCV03.Repositories.contract;
using Microsoft.EntityFrameworkCore;

namespace MCV03.Repositories
{
    public class PlanRepository : IPlanRepository
    {

        private readonly GymDbContext _context;

        public PlanRepository(GymDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            var plans = await _context.Plans.AsNoTracking().ToListAsync(ct);

            return plans;
        }

    }
}
