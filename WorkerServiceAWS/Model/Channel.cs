using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkerServiceAWS.Model
{
    public class Channel
    {
        public int ChannelId { get; set; }
        public string? ChannelName { get; set; }
        public string? Enabled { get; set; }
        public DateTime StartDate { get; set; }
    }
}
