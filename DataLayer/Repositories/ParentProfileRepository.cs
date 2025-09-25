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
    }
}
