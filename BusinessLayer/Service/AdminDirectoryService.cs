using BusinessLayer.DTOs.Admin.Directory;
using BusinessLayer.Service.Interface;
using DataLayer.Entities;
using DataLayer.Enum;
using DataLayer.Repositories.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BusinessLayer.DTOs.Admin.Directory.AdminListDtos;

namespace BusinessLayer.Service
{
    public class AdminDirectoryService : IAdminDirectoryService
    {
        private readonly IUnitOfWork _uow;
        public AdminDirectoryService(IUnitOfWork uow) => _uow = uow;

        public async Task<PaginationResult<TutorListItemDto>> GetTutorsPagedAsync(int page, int pageSize)
        {
            var result = await _uow.Users.GetPagedByRoleAsync("Tutor", page, pageSize);

            var mapped = result.Data.Select(u => new TutorListItemDto
            {
                TutorId = u.Id,
                Username = u.UserName,
                Email = u.Email!,
                Status = u.Status.ToString(),
                IsBanned = u.IsBanned || u.Status == AccountStatus.Banned,
                CreateDate = u.CreatedAt
            }).ToList();

            return new PaginationResult<TutorListItemDto>(mapped, result.TotalCount, result.PageNumber, result.PageSize);
        }

        public async Task<AdminStudentListPageDto> GetStudentsPagedAsync(int page, int pageSize)
        {
            var result = await _uow.Users.GetPagedByRoleAsync("Student", page, pageSize);
            return new AdminStudentListPageDto
            {
                Data = result.Data.Select(u => new StudentListItemDto
                {
                    StudentId = u.Id,
                    Username = u.UserName,
                    Email = u.Email!,
                    IsBanned = u.IsBanned || u.Status == AccountStatus.Banned,
                    CreateDate = u.CreatedAt
                }).ToList(),
                TotalCount = result.TotalCount,
                Page = result.PageNumber,
                PageSize = result.PageSize
            };
        }

        public async Task<AdminParentListPageDto> GetParentsPagedAsync(int page, int pageSize)
        {
            var result = await _uow.Users.GetPagedByRoleAsync("Parent", page, pageSize);
            return new AdminParentListPageDto
            {
                Data = result.Data.Select(u => new ParentListItemDto
                {
                    ParentId = u.Id,
                    Username = u.UserName,
                    Email = u.Email!,
                    IsBanned = u.IsBanned || u.Status == AccountStatus.Banned,
                    CreateDate = u.CreatedAt
                }).ToList(),
                TotalCount = result.TotalCount,
                Page = result.PageNumber,
                PageSize = result.PageSize
            };
        }

        public async Task<AdminStudentDetailDto?> GetStudentDetailAsync(string userId)
        {
            var u = await _uow.Users.GetDetailByIdAsync(userId);
            if (u == null || u.RoleName != "Student") return null;

            var sp = await _uow.StudentProfiles.GetByUserIdAsync(userId);

            return new AdminStudentDetailDto
            {
                StudentId = u.Id,
                Username = u.UserName,
                Email = u.Email!,
                IsBanned = u.IsBanned || u.Status == AccountStatus.Banned,
                CreateDate = u.CreatedAt,

                EducationLevelId = sp?.EducationLevelId,
                PreferredSubjects = sp?.PreferredSubjects,
                Phone = u.Phone,
                Address = u.Address,
                Gender = u.Gender?.ToString(),
                DateOfBirth = u.DateOfBirth
            };
        }

        public async Task<AdminParentDetailDto?> GetParentDetailAsync(string userId)
        {
            var u = await _uow.Users.GetDetailByIdAsync(userId);
            if (u == null || u.RoleName != "Parent") return null;

            var (parent, linkedStu, linkedStuUser) = await _uow.ParentProfiles.GetWithLinkedStudentAsync(userId);

            return new AdminParentDetailDto
            {
                ParentId = u.Id,
                Username = u.UserName,
                Email = u.Email!,
                IsBanned = u.IsBanned || u.Status == AccountStatus.Banned,
                CreateDate = u.CreatedAt,

                Relationship = parent?.Relationship,
                Phone = u.Phone,
                Address = u.Address,
                Gender = u.Gender?.ToString(),
                DateOfBirth = u.DateOfBirth,

                LinkedStudentId = linkedStu?.Id,
                LinkedStudentUsername = linkedStuUser?.UserName,
                LinkedStudentEmail = linkedStuUser?.Email
            };
        }
    }
}
