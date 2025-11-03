//using BusinessLayer.DTOs.Admin.Parent;
//using BusinessLayer.Helper;
//using BusinessLayer.Service.Interface;
//using DataLayer.Entities;
//using DataLayer.Enum;
//using DataLayer.Repositories.Abstraction;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace BusinessLayer.Service
//{
//    public class ParentChildrenService : IParentChildrenService
//    {
//        private readonly IUnitOfWork _uow;

//        public ParentChildrenService(IUnitOfWork uow) => _uow = uow;

//        /// <summary>
//        /// Chuẩn hoá EducationLevelId: nhận vào Id hoặc LevelName, trả về Id hợp lệ (hoặc null nếu không tìm).
//        /// </summary>
//        //private async Task<string?> NormalizeEducationLevelIdAsync(string? value)
//        //{
//        //    if (string.IsNullOrWhiteSpace(value)) return null;

//        //    // 1) Thử như Id
//        //    var byId = await _uow.EducationLevels.GetByIdAsync(value);
//        //    if (byId != null) return byId.Id;

//        //    // 2) Thử như LevelName (không phân biệt hoa/thường, bỏ khoảng trắng ở 2 đầu)
//        //    var normalized = value.Trim().ToLower();
//        //    var byName = await _uow.EducationLevels.GetAsync(e =>
//        //        e.LevelName != null && e.LevelName.Trim().ToLower() == normalized
//        //    );
//        //    return byName?.Id;
//        //}

//        public async Task<PaginationResult<ChildListItemDto>> GetMyChildrenPagedAsync(string parentUserId, int page, int pageSize)
//        {
//            var rs = await _uow.ParentProfiles.GetChildrenPagedAsync(parentUserId, page, pageSize);
//            var mapped = rs.Data.Select(x => new ChildListItemDto
//            {
//                StudentId = x.Item2.Id,
//                StudentUserId = x.Item3.Id,
//                Username = x.Item3.UserName,
//                Email = x.Item3.Email,
//                AvatarUrl = x.Item3.AvatarUrl,
//                CreateDate = x.Item2.CreatedAt,
//                Relationship = x.Item1.Relationship,
//                EducationLevelId = x.Item2.EducationLevelId,
//                EducationLevelName = x.Item4?.LevelName
//            }).ToList();

//            return new PaginationResult<ChildListItemDto>(mapped, rs.TotalCount, rs.PageNumber, rs.PageSize);
//        }

//        public async Task<ChildDetailDto?> GetChildDetailAsync(string parentUserId, string studentId)
//        {
//            var link = await _uow.ParentProfiles.GetLinkAsync(parentUserId, studentId);
//            if (link == null) return null;

//            var stu = await _uow.StudentProfiles.GetByIdAsync(studentId);
//            if (stu == null) return null;

//            // đảm bảo include nếu repo không include
//            await _uow.StudentProfiles.GetByUserIdAsync(stu.UserId!);

//            var u = await _uow.Users.GetByIdAsync(stu.UserId!);
//            var eduName = stu.EducationLevel?.LevelName;

//            return new ChildDetailDto
//            {
//                StudentId = stu.Id,
//                StudentUserId = u!.Id,
//                Username = u.UserName,
//                Email = u.Email,
//                AvatarUrl = u.AvatarUrl,
//                Phone = u.Phone,
//                Address = u.Address,
//                Gender = u.Gender?.ToString().ToLowerInvariant(),
//                DateOfBirth = u.DateOfBirth,
//                EducationLevelId = stu.EducationLevelId,
//                EducationLevelName = eduName,
//                PreferredSubjects = stu.PreferredSubjects,
//                Relationship = link.Relationship,
//                CreateDate = stu.CreatedAt,
//                UpdatedAt = stu.UpdatedAt
//            };
//        }

//        public async Task<(bool ok, string message, ChildDetailDto? data)> CreateChildAsync(string parentUserId, CreateChildRequest req)
//        {
//            // 1) Validate parent
//            var parent = await _uow.Users.GetByIdAsync(parentUserId);
//            if (parent == null || parent.RoleName != "Parent")
//                return (false, "tài khoản không hợp lệ", null);

//            // 2) Chuẩn hoá và kiểm tra email
//            var email = string.IsNullOrWhiteSpace(req.Email)
//                ? EmailHelper.GenerateNoEmail(req.Username)
//                : req.Email.Trim();

//            if (await _uow.Users.ExistsByEmailAsync(email))
//                return (false, "email đã tồn tại trong hệ thống", null);

//            // 3) Tìm role Student (RoleName là enum -> HasConversion<string>())
//            var role = await _uow.Roles.GetAsync(r => r.RoleName == RoleEnum.Student);
//            if (role == null)
//            {
//                // Thử thêm 1 phương án fallback nếu trong DB lưu kiểu string thuần (hiếm khi cần)
//                role = await _uow.Roles.GetAsync(r => r.RoleName.ToString() == "Student");
//            }
//            if (role == null)
//                return (false, "không tìm thấy role Student. Vui lòng seed dữ liệu Role: Admin, Tutor, Student, Parent", null);

//            // 4) Chuẩn hoá EducationLevelId (Id hoặc LevelName)
//            var normalizedEduId = await NormalizeEducationLevelIdAsync(req.EducationLevelId);
//            if (req.EducationLevelId != null && normalizedEduId == null)
//                return (false, "bậc học không tồn tại", null);

//            // 5) Mật khẩu khởi tạo
//            var pwd = string.IsNullOrWhiteSpace(req.InitialPassword)
//                ? Guid.NewGuid().ToString("N")[..10]
//                : req.InitialPassword.Trim();

//            // 6) Tạo user con
//            var childUser = new User
//            {
//                UserName = string.IsNullOrWhiteSpace(req.Username) ? "Student" : req.Username.Trim(),
//                Email = email,
//                PasswordHash = Helper.HashPasswordHelper.HashPassword(pwd),
//                Phone = req.Phone,
//                Address = req.Address,
//                RoleId = role.Id,
//                RoleName = role.RoleName.ToString(),
//                Status = AccountStatus.Active, // Student được Active
//                AvatarUrl = Helper.AvatarHelper.ForStudent(),
//                CreatedAt = DateTime.Now,
//                UpdatedAt = DateTime.Now
//            };

//            await _uow.Users.CreateAsync(childUser);

//            // 7) Tạo StudentProfile (dùng Id đã normalize)
//            var sp = new StudentProfile
//            {
//                UserId = childUser.Id,
//                EducationLevelId = normalizedEduId,
//                PreferredSubjects = req.PreferredSubjects,
//                CreatedAt = DateTime.Now,
//                UpdatedAt = DateTime.Now
//            };
//            await _uow.StudentProfiles.CreateAsync(sp);

//            // 8) Tạo link Parent–Student
//            var link = new ParentProfile
//            {
//                UserId = parentUserId,
//                LinkedStudentId = sp.Id,
//                Relationship = string.IsNullOrWhiteSpace(req.Relationship) ? "Con" : req.Relationship.Trim(),
//                CreatedAt = DateTime.Now,
//                UpdatedAt = DateTime.Now
//            };
//            await _uow.ParentProfiles.CreateAsync(link);

//            await _uow.SaveChangesAsync();

//            // 9) Return detail
//            var eduName = (await _uow.EducationLevels.GetByIdAsync(sp.EducationLevelId ?? ""))?.LevelName;
//            var detail = new ChildDetailDto
//            {
//                StudentId = sp.Id,
//                StudentUserId = childUser.Id,
//                Username = childUser.UserName,
//                Email = childUser.Email,
//                AvatarUrl = childUser.AvatarUrl,
//                Phone = childUser.Phone,
//                Address = childUser.Address,
//                EducationLevelId = sp.EducationLevelId,
//                EducationLevelName = eduName,
//                PreferredSubjects = sp.PreferredSubjects,
//                Relationship = link.Relationship,
//                CreateDate = sp.CreatedAt,
//                UpdatedAt = sp.UpdatedAt
//            };

//            return (true, "tạo tài khoản con thành công", detail);
//        }

//        public async Task<(bool ok, string message)> LinkExistingChildAsync(string parentUserId, LinkExistingChildRequest req)
//        {
//            var parent = await _uow.Users.GetByIdAsync(parentUserId);
//            if (parent == null || parent.RoleName != "Parent")
//                return (false, "tài khoản không hợp lệ");

//            if (string.IsNullOrWhiteSpace(req.StudentEmail))
//                return (false, "thiếu email học sinh");

//            var childUser = await _uow.Users.FindByEmailAsync(req.StudentEmail.Trim());
//            if (childUser == null)
//                return (false, "email không tồn tại trong hệ thống");

//            if (childUser.RoleName != "Student")
//                return (false, "email này không phải tài khoản học sinh");

//            var stuProfile = await _uow.StudentProfiles.GetAsync(s => s.UserId == childUser.Id);
//            if (stuProfile == null)
//            {
//                // Auto-provision StudentProfile để tiện cho Parent link
//                stuProfile = new StudentProfile
//                {
//                    UserId = childUser.Id,
//                    CreatedAt = DateTime.Now,
//                    UpdatedAt = DateTime.Now
//                };
//                await _uow.StudentProfiles.CreateAsync(stuProfile);
//            }

//            if (await _uow.ParentProfiles.ExistsLinkAsync(parentUserId, stuProfile.Id))
//                return (false, "đã liên kết học sinh này rồi");

//            var link = new ParentProfile
//            {
//                UserId = parentUserId,
//                LinkedStudentId = stuProfile.Id,
//                Relationship = string.IsNullOrWhiteSpace(req.Relationship) ? "Con" : req.Relationship!.Trim(),
//                CreatedAt = DateTime.Now,
//                UpdatedAt = DateTime.Now
//            };

//            await _uow.ParentProfiles.CreateAsync(link);
//            await _uow.SaveChangesAsync();

//            return (true, "liên kết học sinh thành công");
//        }

//        public async Task<(bool ok, string message, ChildDetailDto? data)> UpdateChildAsync(string parentUserId, string studentId, UpdateChildRequest req)
//        {
//            var link = await _uow.ParentProfiles.GetLinkAsync(parentUserId, studentId);
//            if (link == null) return (false, "bạn không có quyền cập nhật học sinh này", null);

//            var sp = await _uow.StudentProfiles.GetByIdAsync(studentId);
//            if (sp == null) return (false, "không tìm thấy student profile", null);

//            var u = await _uow.Users.GetByIdAsync(sp.UserId!);
//            if (u == null) return (false, "không tìm thấy user của học sinh", null);

//            if (!string.IsNullOrWhiteSpace(req.Username)) u.UserName = req.Username.Trim();
//            if (!string.IsNullOrWhiteSpace(req.Phone)) u.Phone = req.Phone.Trim();
//            if (!string.IsNullOrWhiteSpace(req.Address)) u.Address = req.Address.Trim();
//            u.UpdatedAt = DateTime.Now;
//            await _uow.Users.UpdateAsync(u);

//            // Chuẩn hoá EducationLevelId nếu có cập nhật
//            if (!string.IsNullOrWhiteSpace(req.EducationLevelId))
//            {
//                var normalizedEduId = await NormalizeEducationLevelIdAsync(req.EducationLevelId);
//                if (normalizedEduId == null)
//                    return (false, "bậc học không tồn tại", null);
//                sp.EducationLevelId = normalizedEduId;
//            }

//            if (req.PreferredSubjects != null) sp.PreferredSubjects = req.PreferredSubjects;
//            sp.UpdatedAt = DateTime.Now;
//            await _uow.StudentProfiles.UpdateAsync(sp);

//            await _uow.SaveChangesAsync();

//            //var eduName = (await _uow.EducationLevels.GetByIdAsync(sp.EducationLevelId ?? ""))?.LevelName;

//            var detail = new ChildDetailDto
//            {
//                StudentId = sp.Id,
//                StudentUserId = u.Id,
//                Username = u.UserName,
//                Email = u.Email,
//                AvatarUrl = u.AvatarUrl,
//                Phone = u.Phone,
//                Address = u.Address,
//                //EducationLevelId = sp.EducationLevelId,
//                //EducationLevelName = eduName,
//                PreferredSubjects = sp.PreferredSubjects,
//                Relationship = link.Relationship,
//                CreateDate = sp.CreatedAt,
//                UpdatedAt = sp.UpdatedAt
//            };
//            return (true, "cập nhật học sinh thành công", detail);
//        }

//        public async Task<(bool ok, string message)> UnlinkChildAsync(string parentUserId, string studentId)
//        {
//            var link = await _uow.ParentProfiles.GetLinkAsync(parentUserId, studentId);
//            if (link == null) return (false, "không tìm thấy liên kết với học sinh này");

//            await _uow.ParentProfiles.RemoveAsync(link);
//            await _uow.SaveChangesAsync();
//            return (true, "đã hủy liên kết học sinh");
//        }
//    }
//}
