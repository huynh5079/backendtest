using BusinessLayer.DTOs.Admin.EducationLevel;
using DataLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Service.Interface
{
    public interface IEducationLevelService
    {
        Task<PaginationResult<EducationLevelDto>> GetEducationLevelsPagedAsync(string? search, int page, int pageSize);
        Task<EducationLevelDto?> GetEducationLevelAsync(string id);
        Task<(bool ok, string message, EducationLevelDto? data)> CreateEducationLevelAsync(CreateEducationLevelRequest req);
        Task<(bool ok, string message, EducationLevelDto? data)> UpdateEducationLevelAsync(string id, UpdateEducationLevelRequest req);
        Task<(bool ok, string message)> DeleteEducationLevelAsync(string id);
    }
}
