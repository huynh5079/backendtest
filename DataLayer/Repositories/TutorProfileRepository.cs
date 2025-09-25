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
    }
}
