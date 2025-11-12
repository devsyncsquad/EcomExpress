using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkerServiceAWS.Model
{
    public class Store
    {
        public int StoreId { get; set; }
        public string StoreName { get; set; }
        public string Marketplace { get; set; }
        public string RefreshToken { get; set; }
        public string LAWClientId { get; set; }
        public string LAWClientSecretId { get; set; }
        public string AwsAccessKey { get; set; }
        public string AwsSecretKey { get; set; }
        public string AwsRoleArn { get; set; }
        public string StoreStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string BaseUrl { get; set; }
        public string SandBoxUrl { get; set; }

        public int ChannelId { get; set; }
        public int ClientId { get; set; }
        //public ClientChannel ClientChannel { get; set; }

        //public ICollection<Schedule> Schedules { get; set; }
    }
}
