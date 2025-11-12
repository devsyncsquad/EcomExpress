using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace WorkerServiceAWS.Model
{
    public class Api
    {
        public int ApiId { get; set; }
        public string ApiName { get; set; }
        public string ApiUrl { get; set; }
        public string HttpMethod { get; set; }
        public string? RequestBody { get; set; }
        public string? Headers { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string MethodName { get; set; }
        public bool IncludeInSyncing { get; set; }
        public string SyncDbTable { get; set; }
        public string Description { get; set; }

        public int ChannelId { get; set; }
        public Channel Channel { get; set; }
        //public Store Store { get; set; }
    }

}
