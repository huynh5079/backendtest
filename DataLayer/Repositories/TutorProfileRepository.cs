using DataLayer.Entities;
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
            // User.RoleName = "Tutor" và User.Status = "Đợi Admin xét duyệt"
            var q = from t in _context.TutorProfiles
                    join u in _context.Users on t.UserId equals u.Id
                    where u.RoleName == "Tutor" && u.Status == "Đợi Admin xét duyệt"
                    select new { u, t };
            var list = await q.ToListAsync();
            return list.Select(x => (x.u, x.t)).ToList();
        }
    }
}
