//using BusinessLayer.DTOs.Admin.EducationLevel;
//using BusinessLayer.Service.Interface;
//using DataLayer.Entities;
//using DataLayer.Repositories.Abstraction;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace BusinessLayer.Service
//{
//    public class EducationLevelService : IEducationLevelService
//    {
//        private readonly IUnitOfWork _uow;
//        public EducationLevelService(IUnitOfWork uow) => _uow = uow;

//        public async Task<PaginationResult<EducationLevelDto>> GetEducationLevelsPagedAsync(string? search, int page, int pageSize)
//        {
//            //var rs = await _uow.EducationLevels.SearchPagedAsync(search, page, pageSize);
//            var mapped = rs.Data.Select(e => new EducationLevelDto
//            {
//                Id = e.Id,
//                LevelName = e.LevelName,
//                CreatedAt = e.CreatedAt
//            }).ToList();
//            return new PaginationResult<EducationLevelDto>(mapped, rs.TotalCount, rs.PageNumber, rs.PageSize);
//        }

//        public async Task<EducationLevelDto?> GetEducationLevelAsync(string id)
//        {
//            var e = await _uow.EducationLevels.GetByIdAsync(id);
//            if (e == null) return null;
//            return new EducationLevelDto { Id = e.Id, LevelName = e.LevelName, CreatedAt = e.CreatedAt };
//        }

//        public async Task<(bool ok, string message, EducationLevelDto? data)> CreateEducationLevelAsync(CreateEducationLevelRequest req)
//        {
//            var name = req.LevelName.Trim();
//            if (await _uow.EducationLevels.ExistsByNameAsync(name))
//                return (false, "tên bậc học đã tồn tại", null);

//            var entity = new DataLayer.Entities.EducationLevel
//            {
//                LevelName = name,
//                CreatedAt = DateTime.Now,
//                UpdatedAt = DateTime.Now
//            };
//            await _uow.EducationLevels.CreateAsync(entity);
//            await _uow.SaveChangesAsync();

//            var dto = new EducationLevelDto { Id = entity.Id, LevelName = entity.LevelName, CreatedAt = entity.CreatedAt };
//            return (true, "tạo bậc học thành công", dto);
//        }

//        public async Task<(bool ok, string message, EducationLevelDto? data)> UpdateEducationLevelAsync(string id, UpdateEducationLevelRequest req)
//        {
//            var e = await _uow.EducationLevels.GetByIdAsync(id);
//            if (e == null) return (false, "bậc học không tồn tại", null);

//            var name = req.LevelName.Trim();
//            if (await _uow.EducationLevels.ExistsByNameAsync(name, excludeId: id))
//                return (false, "tên bậc học đã tồn tại", null);

//            e.LevelName = name;
//            e.UpdatedAt = DateTime.Now;
//            await _uow.EducationLevels.UpdateAsync(e);
//            await _uow.SaveChangesAsync();

//            var dto = new EducationLevelDto { Id = e.Id, LevelName = e.LevelName, CreatedAt = e.CreatedAt };
//            return (true, "cập nhật thành công", dto);
//        }

//        public async Task<(bool ok, string message)> DeleteEducationLevelAsync(string id)
//        {
//            var e = await _uow.EducationLevels.GetByIdAsync(id);
//            if (e == null) return (false, "bậc học không tồn tại");

//            if (await _uow.EducationLevels.IsInUseAsync(id))
//                return (false, "không thể xóa: bậc học đang được sử dụng");

//            try
//            {
//                await _uow.EducationLevels.RemoveAsync(e);
//                await _uow.SaveChangesAsync();
//                return (true, "xóa thành công");
//            }
//            catch (DbUpdateException)
//            {
//                return (false, "không thể xóa: bậc học đang được sử dụng");
//            }
//        }
//    }
//}
