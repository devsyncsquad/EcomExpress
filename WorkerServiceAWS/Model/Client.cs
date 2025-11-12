using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkerServiceAWS.Model
{
    public class Client
    {
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public string Address { get; set; }
        public string Enabled { get; set; }
        public int NoOfStores { get; set; }
        public int NoOfChannels { get; set; }

        public ICollection<ClientChannel> ClientChannels { get; set; }
    }
}
