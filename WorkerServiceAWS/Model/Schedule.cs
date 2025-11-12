using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkerServiceAWS.Model
{
    public class Schedule
    {
        public int ScheduleId { get; set; }

        public int ApiId { get; set; }
        public int StoreId { get; set; }
        public int IntervalMinutes { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public DateTime? LastRunAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? Description { get; set; }
        public string? ApiRunByOrder { get; set; }
        public int ClientId { get; set; }
        public string Enable { get; set; } 
        public string InProgress { get; set; }
        public DateTime? ProgressStartTime { get; set; }

        public Api Api { get; set; }
        public Store Store { get; set; }
    }
}
