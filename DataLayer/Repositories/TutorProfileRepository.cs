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
            => await _dbSet.Include(t => t.User)
                       .FirstOrDefaultAsync(t => t.UserId == userId);

        public async Task<IReadOnlyList<(User user, TutorProfile profile)>> GetPendingTutorsAsync()
        {
            var query = from p in _context.TutorProfiles
                        join u in _context.Users on p.UserId equals u.Id
                        where u.RoleName == "Tutor" && u.Status == AccountStatus.PendingApproval
                        select new { user = u, profile = p };

            var rows = await query.ToListAsync();
            return rows.Select(x => (x.user, x.profile)).ToList();
        }

        public async Task<PaginationResult<TutorProfile>> GetApprovedPagedAsync(int pageNumber, int pageSize)
        {
            IQueryable<TutorProfile> q = _dbSet
                .Include(t => t.User)
                .Where(t => t.ReviewStatus == ReviewStatus.Approved
                            && t.User != null
                            && t.User.Status == AccountStatus.Active
                            && !t.User.IsBanned)
                .OrderByDescending(t => t.User!.CreatedAt);

            var total = await q.CountAsync();
            var items = await q.Skip((pageNumber - 1) * pageSize)
                               .Take(pageSize)
                               .ToListAsync();
            return new PaginationResult<TutorProfile>(items, total, pageNumber, pageSize);
        }

        public async Task<TutorProfile?> GetApprovedByUserIdAsync(string userId)
            => await _dbSet.Include(t => t.User)
                           .FirstOrDefaultAsync(t => t.UserId == userId
                                                   && t.ReviewStatus == ReviewStatus.Approved
                                                   && t.User != null
                                                   && t.User.Status == AccountStatus.Active
                                                   && !t.User.IsBanned);

        public async Task<string?> GetTutorUserIdByTutorProfileIdAsync(string tutorProfileId)
        {
            var tp = await _dbSet.AsNoTracking()
                                 .Where(t => t.Id == tutorProfileId)
                                 .Select(t => t.UserId)
                                 .FirstOrDefaultAsync();
            return tp;
        }
    }
}
