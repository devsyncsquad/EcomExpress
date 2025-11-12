using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace WorkerServiceAWS.Model
{
    public class ClientChannel
    {
        public int ClientChannelId { get; set; }
        public int ChannelId { get; set; }
        public int ClientId { get; set; }
        public bool Enabled { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        public Client Client { get; set; }
        public Channel Channel { get; set; }
    }
}
