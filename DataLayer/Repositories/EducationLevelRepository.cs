//using DataLayer.Entities;
//using DataLayer.Repositories.Abstraction;
//using DataLayer.Repositories.GenericType;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace DataLayer.Repositories
//{
//    public class EducationLevelRepository : GenericRepository<EducationLevel>, IEducationLevelRepository
//    {
//        public EducationLevelRepository(TpeduContext ctx) : base(ctx) { }
//        public async Task<EducationLevel?> GetByIdAsync(string id)
//            => await _dbSet.FindAsync(id);

//        public async Task<bool> ExistsByNameAsync(string levelName, string? excludeId = null)
//        {
//            var q = _dbSet.AsQueryable();
//            q = q.Where(x => x.LevelName != null && x.LevelName.ToLower() == levelName.ToLower());
//            if (!string.IsNullOrEmpty(excludeId))
//                q = q.Where(x => x.Id != excludeId);
//            return await q.AnyAsync();
//        }

//        public async Task<PaginationResult<EducationLevel>> SearchPagedAsync(string? search, int pageNumber, int pageSize)
//        {
//            var q = _dbSet.AsQueryable();
//            if (!string.IsNullOrWhiteSpace(search))
//            {
//                var s = search.Trim().ToLower();
//                q = q.Where(x => x.LevelName != null && x.LevelName.ToLower().Contains(s));
//            }
//            q = q.OrderByDescending(x => x.CreatedAt);

//            var total = await q.CountAsync();
//            var items = await q.Skip((pageNumber - 1) * pageSize)
//                               .Take(pageSize)
//                               .ToListAsync();
//            return new PaginationResult<EducationLevel>(items, total, pageNumber, pageSize);
//        }

//        public async Task<bool> IsInUseAsync(string eduLevelId)
//        {
//            var usedInStudent = await _context.StudentProfiles.AnyAsync(s => s.EducationLevelId == eduLevelId);
//            var usedInReq = await _context.ClassRequests.AnyAsync(r => r.EducationLevelId == eduLevelId);
//            var usedInClass = await _context.Classes.AnyAsync(c => c.EducationLevelId == eduLevelId);
//            return usedInStudent || usedInReq || usedInClass;
//        }
//    }
//}
