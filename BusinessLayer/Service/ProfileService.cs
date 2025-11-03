using BusinessLayer.DTOs.Media;
using BusinessLayer.DTOs.Profile;
using BusinessLayer.Service.Interface;
using BusinessLayer.Storage;
using BusinessLayer.Utils;
using DataLayer.Entities;
using DataLayer.Enum;
using DataLayer.Repositories.Abstraction;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Service
{
    public class ProfileService : IProfileService
    {
        private readonly IUnitOfWork _uow;
        private readonly IFileStorageService _storage;
        private readonly IMediaService _media;

        public ProfileService(IUnitOfWork uow, IFileStorageService storage, IMediaService media)
        {
            _uow = uow; 
            _storage = storage; 
            _media = media;
        }

        public async Task<MyProfileDto> GetMyProfileAsync(string userId)
        {
            var user = await _uow.Users.FindWithRoleByIdAsync(userId)
                       ?? throw new InvalidOperationException("User không tồn tại");

            var res = new MyProfileDto
            {
                Username = user.UserName,
                Email = user.Email,
                Phone = user.Phone,
                Gender = user.Gender?.ToString().ToLowerInvariant(),
                DateOfBirth = user.DateOfBirth?.ToString("dd-MM-yyyy"),
                Address = user.Address,
                Role = user.RoleName,
                AvatarUrl = user.AvatarUrl
            };

            // Media
            var medias = await _uow.Media.GetByOwnerAsync(userId);
            res.IdentityDocuments = medias
                .Where(m => m.Context == UploadContext.IdentityDocument)
                .Select(m => new MediaItemDto
                {
                    Id = m.Id,
                    Url = m.FileUrl,
                    FileName = m.FileName,
                    ContentType = m.MediaType,
                    FileSize = m.FileSize
                }).ToList();

            // Role-specific
            if (user.RoleName == nameof(RoleEnum.Student))
            {
                var sp = await _uow.StudentProfiles.GetByUserIdAsync(userId);
                if (sp != null)
                {
                    //res.StudentEducationLevel = sp.EducationLevelId;
                    res.StudentPreferredSubjects = sp.PreferredSubjects;
                }
            }
            else if (user.RoleName == nameof(RoleEnum.Parent))
            {
                var (parent, linkedStu, linkedStuUser) = await _uow.ParentProfiles.GetWithLinkedStudentAsync(userId);
                if (parent != null)
                {
                    res.ParentRelationship = parent.Relationship;
                    res.LinkedStudentUsername = linkedStuUser?.UserName;
                }
            }
            else if (user.RoleName == nameof(RoleEnum.Tutor))
            {
                var tp = await _uow.TutorProfiles.GetByUserIdAsync(userId);
                if (tp != null)
                {
                    res.TutorBio = tp.Bio;
                    res.TutorEducationLevel = tp.EducationLevel;
                    res.TutorUniversity = tp.University;
                    res.TutorMajor = tp.Major;
                    res.TutorExperienceYears = tp.TeachingExperienceYears;
                    res.TutorTeachingSubjects = tp.TeachingSubjects;
                    res.TutorTeachingLevel = tp.TeachingLevel;
                    res.TutorSpecialSkills = tp.SpecialSkills;

                    var certs = await _uow.Media.GetCertificatesByTutorProfileAsync(tp.Id!);
                    res.Certificates = certs.Select(m => new MediaItemDto
                    {
                        Id = m.Id,
                        Url = m.FileUrl,
                        FileName = m.FileName,
                        ContentType = m.MediaType,
                        FileSize = m.FileSize
                    }).ToList();
                }
            }

            return res;
        }

        public async Task UpdateStudentAsync(string userId, UpdateStudentProfileRequest dto)
        {
            var user = await _uow.Users.GetByIdAsync(userId) ?? throw new InvalidOperationException("User không tồn tại");
            if (user.RoleName != nameof(RoleEnum.Student))
                throw new InvalidOperationException("Chỉ student mới dùng API này");

            if (!string.IsNullOrWhiteSpace(dto.Username)) user.UserName = dto.Username.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Phone)) user.Phone = dto.Phone.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Gender))
            {
                if (Enum.TryParse<Gender>(dto.Gender, true, out var g)) user.Gender = g;
            }
            if (!string.IsNullOrWhiteSpace(dto.Address)) user.Address = dto.Address.Trim();

            if (dto.DateOfBirth.HasValue)
            {
                AgeUtil.ValidateDob(dto.DateOfBirth);
                user.DateOfBirth = dto.DateOfBirth;
            }

            await _uow.Users.UpdateAsync(user);

            var sp = await _uow.StudentProfiles.GetByUserIdAsync(userId) ?? new StudentProfile { UserId = userId };
            //if (dto.EducationLevelId != null) sp.EducationLevelId = dto.EducationLevelId;
            if (dto.PreferredSubjects != null) sp.PreferredSubjects = dto.PreferredSubjects;

            if (string.IsNullOrEmpty(sp.Id))
                await _uow.StudentProfiles.CreateAsync(sp);
            else
                await _uow.StudentProfiles.UpdateAsync(sp);

            await _uow.SaveChangesAsync();
        }

        public async Task UpdateParentAsync(string userId, UpdateParentProfileRequest dto)
        {
            var user = await _uow.Users.GetByIdAsync(userId) ?? throw new InvalidOperationException("User không tồn tại");
            if (user.RoleName != nameof(RoleEnum.Parent))
                throw new InvalidOperationException("Chỉ parent mới dùng API này");

            if (!string.IsNullOrWhiteSpace(dto.Username)) user.UserName = dto.Username.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Phone)) user.Phone = dto.Phone.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Gender))
            {
                if (Enum.TryParse<Gender>(dto.Gender, true, out var g)) user.Gender = g;
            }
            if (!string.IsNullOrWhiteSpace(dto.Address)) user.Address = dto.Address.Trim();

            if (dto.DateOfBirth.HasValue)
            {
                AgeUtil.ValidateDob(dto.DateOfBirth);
                user.DateOfBirth = dto.DateOfBirth;
            }

            await _uow.Users.UpdateAsync(user);

            var pp = await _uow.ParentProfiles.GetByUserIdAsync(userId) ?? new ParentProfile { UserId = userId };
            if (dto.Relationship != null) pp.Relationship = dto.Relationship;

            if (string.IsNullOrEmpty(pp.Id))
                await _uow.ParentProfiles.CreateAsync(pp);
            else
                await _uow.ParentProfiles.UpdateAsync(pp);

            await _uow.SaveChangesAsync();
        }

        public async Task UpdateTutorAsync(string userId, UpdateTutorProfileRequest dto, CancellationToken ct = default)
        {
            var user = await _uow.Users.GetByIdAsync(userId) ?? throw new InvalidOperationException("User không tồn tại");
            if (user.RoleName != nameof(RoleEnum.Tutor))
                throw new InvalidOperationException("Chỉ tutor mới dùng API này");

            if (!string.IsNullOrWhiteSpace(dto.Username)) user.UserName = dto.Username.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Phone)) user.Phone = dto.Phone.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Gender))
            {
                if (Enum.TryParse<Gender>(dto.Gender, true, out var g)) user.Gender = g;
            }
            if (!string.IsNullOrWhiteSpace(dto.Address)) user.Address = dto.Address.Trim();

            if (dto.DateOfBirth.HasValue)
            {
                AgeUtil.ValidateDob(dto.DateOfBirth);
                user.DateOfBirth = dto.DateOfBirth;
            }

            // avatar (optional)
            if (dto.AvatarFile is { Length: > 0 })
            {
                var ups = await _storage.UploadManyAsync(new[] { dto.AvatarFile }, UploadContext.Avatar, userId, ct);
                user.AvatarUrl = ups.First().Url;
            }
            await _uow.Users.UpdateAsync(user);

            var tp = await _uow.TutorProfiles.GetByUserIdAsync(userId) ?? new TutorProfile { UserId = userId };
            if (dto.Bio != null) tp.Bio = dto.Bio;
            if (dto.EducationLevel != null) tp.EducationLevel = dto.EducationLevel;
            if (dto.University != null) tp.University = dto.University;
            if (dto.Major != null) tp.Major = dto.Major;
            if (dto.TeachingExperienceYears.HasValue) tp.TeachingExperienceYears = dto.TeachingExperienceYears;
            if (dto.TeachingSubjects != null) tp.TeachingSubjects = string.Join(",", dto.TeachingSubjects);
            if (dto.TeachingLevel != null) tp.TeachingLevel = string.Join(",", dto.TeachingLevel);
            if (dto.SpecialSkills != null) tp.SpecialSkills = string.Join(",", dto.SpecialSkills);

            if (string.IsNullOrEmpty(tp.Id))
                await _uow.TutorProfiles.CreateAsync(tp);
            else
                await _uow.TutorProfiles.UpdateAsync(tp);

            if (dto.NewCertificates is { Count: > 0 })
            {
                var ups = await _storage.UploadManyAsync(dto.NewCertificates, UploadContext.Certificate, userId, ct);
                await _media.SaveTutorCertificatesAsync(userId, tp.Id!, ups);
            }

            await _uow.SaveChangesAsync();
        }
    }
}
