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
    public class EducationLevelRepository : GenericRepository<EducationLevel>, IEducationLevelRepository
    {
        public EducationLevelRepository(TpeduContext ctx) : base(ctx) { }
        public async Task<EducationLevel?> GetByIdAsync(string id)
            => await _dbSet.FindAsync(id);
    }
}
