using System;

namespace BusinessLayer.DTOs.Wallet
{
    public class PayEscrowRequest
    {
        public string ClassId { get; set; } = default!;
        public decimal GrossAmount { get; set; }
        public decimal? CommissionRate { get; set; } // Optional: nếu null sẽ tự động tính từ class
        public string? PayerStudentUserId { get; set; } // nếu parent trả thay
        public int? NumberOfLessons { get; set; } // Số buổi học: 1 = PerLesson (15%), >1 = FullCourse (10%)
    }

    public class ReleaseEscrowRequest
    {
        public string EscrowId { get; set; } = default!;
    }

    public class RefundEscrowRequest
    {
        public string EscrowId { get; set; } = default!;
    }
}


