using BusinessLayer.DTOs.Admin.TutorProfileApproval;
using BusinessLayer.DTOs.Media;
using BusinessLayer.Service.Interface;
using DataLayer.Enum;
using DataLayer.Repositories.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Service
{
    public class TutorProfileApprovalService : ITutorProfileApprovalService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMediaRepository _mediaRepo;

        public TutorProfileApprovalService(IUnitOfWork uow, IMediaRepository mediaRepo)
        {
            _uow = uow;
            _mediaRepo = mediaRepo;
        }

        public async Task<IReadOnlyList<TutorReviewItemDto>> GetPendingAsync()
        {
            var rows = await _uow.TutorProfiles.GetPendingTutorsAsync();
            return rows.Select(x => new TutorReviewItemDto
            {
                UserId = x.user.Id,
                TutorProfileId = x.profile.Id,
                Email = x.user.Email!,
                UserName = x.user.UserName,
                AvatarUrl = x.user.AvatarUrl,
                University = x.profile.University,
                Major = x.profile.Major,
                TeachingExperienceYears = x.profile.TeachingExperienceYears,
                Status = x.user.Status ?? ""
            }).ToList();
        }

        public async Task<TutorReviewDetailDto?> GetDetailAsync(string userId)
        {
            var u = await _uow.Users.FindWithRoleByIdAsync(userId);
            if (u == null || u.RoleName != "Tutor") return null;

            var t = await _uow.TutorProfiles.GetByUserIdAsync(userId);
            if (t == null) return null;

            var idDocs = await _mediaRepo.GetByOwnerAndContextAsync(userId, UploadContext.IdentityDocument);
            var certs = await _mediaRepo.GetCertificatesByTutorProfileAsync(t.Id);

            return new TutorReviewDetailDto
            {
                UserId = u.Id,
                TutorProfileId = t.Id,
                Email = u.Email!,
                UserName = u.UserName,
                AvatarUrl = u.AvatarUrl,
                Phone = u.Phone,
                Address = u.Address,
                Bio = t.Bio,
                ExperienceDetails = t.ExperienceDetails,
                University = t.University,
                Major = t.Major,
                EducationLevel = t.EducationLevel,
                TeachingExperienceYears = t.TeachingExperienceYears,
                TeachingSubjectsCsv = t.TeachingSubjects,
                TeachingLevelCsv = t.TeachingLevel,
                Status = u.Status ?? "",
                IdentityDocuments = idDocs.Select(m => new MediaItemDto
                {
                    Id = m.Id,
                    Url = m.FileUrl,
                    FileName = m.FileName,
                    ContentType = m.MediaType,
                    FileSize = m.FileSize
                }).ToList(),
                Certificates = certs.Select(m => new MediaItemDto
                {
                    Id = m.Id,
                    Url = m.FileUrl,
                    FileName = m.FileName,
                    ContentType = m.MediaType,
                    FileSize = m.FileSize
                }).ToList()
            };
        }

        public async Task<(bool ok, string message)> ApproveAsync(string userId, string adminId)
        {
            // Có thể log adminId vào audit log nếu cần
            var user = await _uow.Users.GetByIdAsync(userId);
            if (user == null || user.RoleName != "Tutor") return (false, "tài khoản không hợp lệ");

            var profile = await _uow.TutorProfiles.GetByUserIdAsync(userId);
            if (profile == null) return (false, "không tìm thấy hồ sơ gia sư");

            if (string.Equals(user.Status, "Đang hoạt động", StringComparison.OrdinalIgnoreCase))
                return (true, "tài khoản đã ở trạng thái hoạt động");

            await using var tx = await _uow.BeginTransactionAsync();
            try
            {
                user.Status = "Đang hoạt động";
                user.UpdatedAt = DateTime.Now;
                await _uow.Users.UpdateAsync(user);

                profile.ApprovedByAdmin = true;
                profile.UpdatedAt = DateTime.Now;
                await _uow.TutorProfiles.UpdateAsync(profile);

                await _uow.SaveChangesAsync();
                await tx.CommitAsync();
                return (true, "duyệt tài khoản thành công");
            }
            catch
            {
                // EF tự rollback khi dispose nếu chưa commit
                throw;
            }
        }

        public async Task<(bool ok, string message)> RejectAsync(string userId, string adminId, string? reason)
        {
            var user = await _uow.Users.GetByIdAsync(userId);
            if (user == null || user.RoleName != "Tutor") return (false, "tài khoản không hợp lệ");

            var profile = await _uow.TutorProfiles.GetByUserIdAsync(userId);
            if (profile == null) return (false, "không tìm thấy hồ sơ gia sư");

            if (string.Equals(user.Status, "Từ chối đăng ký", StringComparison.OrdinalIgnoreCase))
                return (true, "tài khoản đã ở trạng thái bị từ chối");

            await using var tx = await _uow.BeginTransactionAsync();
            try
            {
                user.Status = "Từ chối đăng ký";
                user.UpdatedAt = DateTime.Now;
                await _uow.Users.UpdateAsync(user);

                profile.ApprovedByAdmin = false;
                profile.UpdatedAt = DateTime.Now;

                await _uow.TutorProfiles.UpdateAsync(profile);

                await _uow.SaveChangesAsync();
                await tx.CommitAsync();
                return (true, "từ chối tài khoản thành công");
            }
            catch { throw; }
        }
    }
}
