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
    public class ParentProfileRepository : GenericRepository<ParentProfile>, IParentProfileRepository
    {
        public ParentProfileRepository(TpeduContext ctx) : base(ctx) { }

        public async Task<ParentProfile?> GetByUserIdAsync(string userId)
            => await _dbSet.FirstOrDefaultAsync(p => p.UserId == userId);

        public async Task<(ParentProfile? parent, StudentProfile? linkedStudent, User? linkedStudentUser)> GetWithLinkedStudentAsync(string userId)
        {
            var parent = await _dbSet.FirstOrDefaultAsync(p => p.UserId == userId);
            if (parent == null || string.IsNullOrEmpty(parent.LinkedStudentId))
                return (parent, null, null);

            var stu = await _context.StudentProfiles.Include(s => s.User)
                                                    .FirstOrDefaultAsync(s => s.Id == parent.LinkedStudentId);
            return (parent, stu, stu?.User);
        }

        //public async Task<IReadOnlyList<(ParentProfile, StudentProfile, User, EducationLevel?)>> GetChildrenByParentAsync(string parentUserId)
        //{
        //    var q = _dbSet.Where(p => p.UserId == parentUserId)
        //                  .Join(_context.StudentProfiles.Include(s => s.User).Include(s => s.EducationLevel),
        //                    p => p.LinkedStudentId,
        //                    s => s.Id,
        //                    (p, s) => new { p, s, u = s.User!, edu = s.EducationLevel });

        //    var list = await q.ToListAsync();
        //    return list.Select(x => (x.p, x.s, x.u, x.edu)).ToList();
        //}

        //public async Task<PaginationResult<(ParentProfile, StudentProfile, User, EducationLevel?)>> GetChildrenPagedAsync(string parentUserId, int page, int pageSize)
        //{
        //    var q = _dbSet.Where(p => p.UserId == parentUserId)
        //                  .Join(_context.StudentProfiles.Include(s => s.User).Include(s => s.EducationLevel),
        //                    p => p.LinkedStudentId,
        //                    s => s.Id,
        //                    (p, s) => new { p, s, u = s.User!, edu = s.EducationLevel })
        //                  .OrderByDescending(x => x.s.CreatedAt);

        //    var total = await q.CountAsync();
        //    var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        //    var data = items.Select(x => (x.p, x.s, x.u, x.edu)).ToList();
        //    return new PaginationResult<(ParentProfile, StudentProfile, User, EducationLevel?)>(data, total, page, pageSize);
        //}

        public async Task<ParentProfile?> GetLinkAsync(string parentUserId, string studentId)
            => await _dbSet.FirstOrDefaultAsync(x => x.UserId == parentUserId && x.LinkedStudentId == studentId);

        public async Task<bool> ExistsLinkAsync(string parentUserId, string studentId)
            => await _dbSet.AnyAsync(x => x.UserId == parentUserId && x.LinkedStudentId == studentId);
    }
}
