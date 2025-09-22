using BusinessLayer.Options;
using BusinessLayer.Service.Interface;
using DataLayer.Repositories.Abstraction;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BusinessLayer.Service
{
    public class OtpService : IOtpService
    {
        private readonly IConnectionMultiplexer _redis;
        private readonly IEmailService _email;
        private readonly IUserRepository _users;
        private readonly TimeSpan _otpTtl = TimeSpan.FromMinutes(5);
        private readonly TimeSpan _flagTtl = TimeSpan.FromMinutes(15);

        public OtpService(IConnectionMultiplexer redis, IEmailService email, IUserRepository users)
        {
            _redis = redis; _email = email; _users = users;
        }

        private static string KeyOtp(string email) => $"otp:{email}";
        private static string KeyFlag(string email) => $"otp:verified:{email}";
        private static string KeyThrottle(string email) => $"otp:limit:{email}";

        public async Task SendOtpAsync(string email)
        {
            email = email.Trim().ToLowerInvariant();

            // Không cho verify email đã tồn tại trong DB
            if (await _users.ExistsByEmailAsync(email))
                throw new InvalidOperationException("email đã tồn tại");

            var db = _redis.GetDatabase();

            // throttle 30s
            var throttleKey = KeyThrottle(email);
            if (await db.StringGetAsync(throttleKey) != RedisValue.Null)
                throw new InvalidOperationException("Vui lòng thử lại sau vài giây.");

            var code = Random.Shared.Next(100000, 999999).ToString();
            await db.StringSetAsync(KeyOtp(email), code, _otpTtl);
            await db.StringSetAsync(throttleKey, "1", TimeSpan.FromSeconds(30));

            await _email.SendOtpEmailAsync(email, code);
        }

        public async Task<bool> VerifyOtpAsync(string email, string code)
        {
            email = email.Trim().ToLowerInvariant();
            var db = _redis.GetDatabase();
            var cached = await db.StringGetAsync(KeyOtp(email));
            if (cached.IsNullOrEmpty) return false;

            var ok = string.Equals(cached.ToString(), code, StringComparison.Ordinal);
            if (!ok) return false;

            // set flag verified
            await db.KeyDeleteAsync(KeyOtp(email));
            await db.StringSetAsync(KeyFlag(email), "1", _flagTtl);
            return true;
        }

        public async Task<bool> IsEmailVerifiedAsync(string email)
        {
            var db = _redis.GetDatabase();
            return await db.StringGetAsync(KeyFlag(email.Trim().ToLowerInvariant())) != RedisValue.Null;
        }

        public async Task ConsumeVerifiedFlagAsync(string email)
        {
            var db = _redis.GetDatabase();
            await db.KeyDeleteAsync(KeyFlag(email.Trim().ToLowerInvariant()));
        }
    }

}
