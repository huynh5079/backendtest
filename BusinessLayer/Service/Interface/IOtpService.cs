using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Service.Interface
{
    public interface IOtpService
    {
        Task SendOtpAsync(string email);                // tạo + lưu Redis (TTL) + gửi mail
        Task<bool> VerifyOtpAsync(string email, string code); // kiểm tra mã, set cờ verified (TTL)
        Task<bool> IsEmailVerifiedAsync(string email);
        Task ConsumeVerifiedFlagAsync(string email);    // xóa cờ verified sau khi register
    }

}
