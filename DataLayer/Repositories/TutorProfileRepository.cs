using DataLayer.Entities;
using DataLayer.Enum;
using DataLayer.Repositories.Abstraction;
using DataLayer.Repositories.GenericType;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Repositories
{
    public class TutorProfileRepository : GenericRepository<TutorProfile>, ITutorProfileRepository
    {
        public TutorProfileRepository(TpeduContext ctx) : base(ctx) { }

        public async Task<TutorProfile?> GetByUserIdAsync(string userId)
            => await _dbSet.FirstOrDefaultAsync(t => t.UserId == userId);

        public async Task<IReadOnlyList<(User user, TutorProfile profile)>> GetPendingTutorsAsync()
        {
            var query = from p in _context.TutorProfiles
                        join u in _context.Users on p.UserId equals u.Id
                        where u.RoleName == "Tutor" && u.Status == AccountStatus.PendingApproval
                        select new { user = u, profile = p };

            var rows = await query.ToListAsync();
            return rows.Select(x => (x.user, x.profile)).ToList();
        }
    }
}
