using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.Admin.TutorProfileApproval
{
    // Approve / Reject
    public class RejectTutorRequest
    {
        public string? Reason { get; set; }
    }
}
