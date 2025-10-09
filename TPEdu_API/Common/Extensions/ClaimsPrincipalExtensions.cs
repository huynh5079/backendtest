using System.Security.Claims;

namespace TPEdu_API.Common.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static string? GetUserId(this ClaimsPrincipal user)
            => user?.FindFirstValue("uid");

        /// <summary>
        /// Lấy uid, nếu không có => ném UnauthorizedAccessException
        /// để middleware map thành 401.
        /// </summary>
        public static string RequireUserId(this ClaimsPrincipal user)
        {
            var uid = user.GetUserId();
            if (string.IsNullOrWhiteSpace(uid))
                throw new UnauthorizedAccessException("không xác thực");
            return uid;
        }
    }
}
