using BusinessLayer.DTOs.Admin.TutorProfileApproval;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Service.Interface
{
    public interface ITutorProfileApprovalService
    {
        Task<IReadOnlyList<TutorReviewItemDto>> GetPendingAsync();
        Task<TutorReviewDetailDto?> GetDetailAsync(string userId);
        Task<(bool ok, string message)> ApproveAsync(string userId, string adminId);
        Task<(bool ok, string message)> RejectAsync(string userId, string adminId, string? reason);
    }
}
