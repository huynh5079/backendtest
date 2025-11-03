//using DataLayer.Entities;
//using DataLayer.Repositories.GenericType.Abstraction;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace DataLayer.Repositories.Abstraction
//{
//    public interface ISubjectRepository : IGenericRepository<Subject>
//    {
//        Task<Subject?> GetByIdAsync(string id);
//        Task<bool> ExistsByNameAsync(string name, string? excludeId = null);
//        Task<PaginationResult<Subject>> SearchPagedAsync(string? search, int pageNumber, int pageSize);

//        // Check FK usage để chặn xóa khi đang được tham chiếu
//        Task<bool> IsInUseAsync(string subjectId);
//    }
//}
