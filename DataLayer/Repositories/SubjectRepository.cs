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
//    public class SubjectRepository : GenericRepository<Subject>, ISubjectRepository
//    {
//        public SubjectRepository(TpeduContext ctx) : base(ctx) { }

//        //public async Task<Subject?> GetByIdAsync(string id)
//        //    => await _dbSet.FindAsync(id);

//        public async Task<bool> ExistsByNameAsync(string name, string? excludeId = null)
//        {
//            var q = _dbSet.AsQueryable();
//            q = q.Where(s => s.SubjectName != null && s.SubjectName.ToLower() == name.ToLower());
//            if (!string.IsNullOrEmpty(excludeId))
//                q = q.Where(s => s.Id != excludeId);
//            return await q.AnyAsync();
//        }

//        //public async Task<PaginationResult<Subject>> SearchPagedAsync(string? search, int pageNumber, int pageSize)
//        //{
//        //    var q = _dbSet.AsQueryable();
//        //    if (!string.IsNullOrWhiteSpace(search))
//        //    {
//        //        var s = search.Trim().ToLower();
//        //        q = q.Where(x => x.SubjectName != null && x.SubjectName.ToLower().Contains(s));
//        //    }
//        //    q = q.OrderByDescending(x => x.CreatedAt);

//        //    var total = await q.CountAsync();
//        //    var items = await q.Skip((pageNumber - 1) * pageSize)
//        //                       .Take(pageSize)
//        //                       .ToListAsync();
//        //    return new PaginationResult<Subject>(items, total, pageNumber, pageSize);
//        //}

//        //public async Task<bool> IsInUseAsync(string subjectId)
//        //{
//        //    // Kiểm tra được tham chiếu ở Class hoặc ClassRequest
//        //    var usedInClass = await _context.Classes.AnyAsync(c => c.SubjectId == subjectId);
//        //    var usedInReq = await _context.ClassRequests.AnyAsync(r => r.SubjectId == subjectId);
//        //    return usedInClass || usedInReq;
//        //}
//    }
//}
