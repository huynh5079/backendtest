using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Entities
{
    public partial class RecurringSchedule : BaseEntity
    {
        //public string Id { get; set; } = null!;

        public string ClassId { get; set; } = null!;

        public byte DayOfWeek { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public virtual Class Class { get; set; } = null!;
    }
}
