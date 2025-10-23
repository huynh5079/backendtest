using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Utils
{
    public static class AgeUtil
    {
        /// <summary>
        /// Validate ngày sinh cơ bản:
        /// - Không được ở tương lai
        /// - Năm không quá nhỏ (>= 1900)
        /// </summary>
        public static void ValidateDob(DateTime? dob)
        {
            if (!dob.HasValue) return;

            var date = dob.Value.Date;
            if (date > DateTime.Now.Date)
                throw new ArgumentException("ngày sinh không được ở tương lai");
            if (date.Year < 1950)
                throw new ArgumentException("ngày sinh không hợp lệ");
        }

        /// <summary>
        /// Tính tuổi (số nguyên) tại thời điểm 'today' (mặc định: now).
        /// Trả về null nếu dob = null.
        /// </summary>
        public static int? CalculateAge(DateTime? dob, DateTime? today = null)
        {
            if (!dob.HasValue) return null;

            var date = dob.Value.Date;
            var now = (today ?? DateTime.Now).Date;

            var age = now.Year - date.Year;
            if (date > now.AddYears(-age)) age--;

            return age;
        }

        /// <summary>
        /// Kiểm tra dưới độ tuổi tối thiểu (ví dụ: < 13).
        /// </summary>
        public static bool IsMinor(DateTime? dob, int minAge)
            => CalculateAge(dob) is int age && age < minAge;
    }
}
