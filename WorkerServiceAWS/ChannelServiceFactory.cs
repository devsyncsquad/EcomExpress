using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkerServiceAWS.Model;

namespace WorkerServiceAWS
{
    public class ChannelServiceFactory
    {
        private readonly IServiceProvider _provider;

        public ChannelServiceFactory(IServiceProvider provider)
        {
            _provider = provider;
        }

        public object GetService(int channelId, Store store)
        {
            // Replace with actual channel ID checks
            return channelId switch
            {
                1 => _provider.GetRequiredService<AmazonSPAPIClient>(), // Amazon
                2 => _provider.GetRequiredService<EtsyService>(),       // Etsy
                _ => throw new NotImplementedException("Unsupported channel")
            };
        }
    }
}
