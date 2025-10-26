using BusinessLayer.DTOs.Admin.Subject;
using DataLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Service.Interface
{
    public interface ISubjectService
    {
        Task<PaginationResult<SubjectDto>> GetSubjectsPagedAsync(string? search, int page, int pageSize);
        Task<SubjectDto?> GetSubjectAsync(string id);
        Task<(bool ok, string message, SubjectDto? data)> CreateSubjectAsync(CreateSubjectRequest req);
        Task<(bool ok, string message, SubjectDto? data)> UpdateSubjectAsync(string id, UpdateSubjectRequest req);
        Task<(bool ok, string message)> DeleteSubjectAsync(string id);
    }
}
