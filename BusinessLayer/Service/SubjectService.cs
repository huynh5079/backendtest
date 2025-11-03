//using BusinessLayer.DTOs.Admin.Subject;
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
//    public class SubjectService : ISubjectService
//    {
//        private readonly IUnitOfWork _uow;
//        public SubjectService(IUnitOfWork uow) => _uow = uow;

//        public async Task<PaginationResult<SubjectDto>> GetSubjectsPagedAsync(string? search, int page, int pageSize)
//        {
//            var rs = await _uow.Subjects.SearchPagedAsync(search, page, pageSize);
//            var mapped = rs.Data.Select(s => new SubjectDto
//            {
//                Id = s.Id,
//                SubjectName = s.SubjectName,
//                CreatedAt = s.CreatedAt
//            }).ToList();
//            return new PaginationResult<SubjectDto>(mapped, rs.TotalCount, rs.PageNumber, rs.PageSize);
//        }

//        public async Task<SubjectDto?> GetSubjectAsync(string id)
//        {
//            var s = await _uow.Subjects.GetByIdAsync(id);
//            if (s == null) return null;
//            return new SubjectDto { Id = s.Id, SubjectName = s.SubjectName, CreatedAt = s.CreatedAt };
//        }

//        public async Task<(bool ok, string message, SubjectDto? data)> CreateSubjectAsync(CreateSubjectRequest req)
//        {
//            var name = req.SubjectName.Trim();
//            if (await _uow.Subjects.ExistsByNameAsync(name))
//                return (false, "tên môn đã tồn tại", null);

//            var entity = new Subject
//            {
//                SubjectName = name,
//                CreatedAt = DateTime.Now,
//                UpdatedAt = DateTime.Now
//            };
//            await _uow.Subjects.CreateAsync(entity);
//            await _uow.SaveChangesAsync();

//            var dto = new SubjectDto { 

//                Id = entity.Id, 
//                SubjectName = entity.SubjectName, 
//                CreatedAt = entity.CreatedAt };

//            return (true, "tạo môn thành công", dto);
//        }

//        public async Task<(bool ok, string message, SubjectDto? data)> UpdateSubjectAsync(string id, UpdateSubjectRequest req)
//        {
//            var s = await _uow.Subjects.GetByIdAsync(id);
//            if (s == null) return (false, "môn không tồn tại", null);

//            var name = req.SubjectName.Trim();
//            if (await _uow.Subjects.ExistsByNameAsync(name, excludeId: id))
//                return (false, "tên môn đã tồn tại", null);

//            s.SubjectName = name;
//            s.UpdatedAt = DateTime.Now;
//            await _uow.Subjects.UpdateAsync(s);
//            await _uow.SaveChangesAsync();

//            var dto = new SubjectDto { Id = s.Id, SubjectName = s.SubjectName, CreatedAt = s.CreatedAt };
//            return (true, "cập nhật thành công", dto);
//        }

//        public async Task<(bool ok, string message)> DeleteSubjectAsync(string id)
//        {
//            var s = await _uow.Subjects.GetByIdAsync(id);
//            if (s == null) return (false, "môn không tồn tại");

//            if (await _uow.Subjects.IsInUseAsync(id))
//                return (false, "không thể xóa: môn đang được sử dụng");

//            try
//            {
//                await _uow.Subjects.RemoveAsync(s);
//                await _uow.SaveChangesAsync();
//                return (true, "xóa thành công");
//            }
//            catch (DbUpdateException)
//            {
//                return (false, "không thể xóa: môn đang được sử dụng");
//            }
//        }
//    }
//}
