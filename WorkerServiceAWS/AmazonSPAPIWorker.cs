namespace WorkerServiceAWS
{
    public class AmazonSPAPIWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public AmazonSPAPIWorker(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var scheduler = scope.ServiceProvider.GetRequiredService<ApiSchedulerService>();

                    await scheduler.RunScheduledApisAsync();

                    // Delay between checks (e.g., every 1 minute)
                    await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

                    //var amazonClient = scope.ServiceProvider.GetRequiredService<AmazonSPAPIClient>();
                    //Console.WriteLine("Fetching Amazon Sandbox Orders...");
                    //await amazonClient.GetSandboxOrdersAsync();

                    //Console.WriteLine("Fetching Amazon Buyer info by Orders...");
                    //await amazonClient.GetBuyerInfoAsync("113-5451707-3841862");

                    //Console.WriteLine("Fetching Amazon Eligible shipping services ...");
                    //await amazonClient.GenerateShippingLabelAsync("114-0198818-2192209");

                    //Console.WriteLine("Fetching GetOrderItemsAsync...");
                    //await amazonClient.GetAndSaveOrderItems("114-0198818-2192209");

                    //Console.WriteLine("Fetching Eligible Shipping Services...");
                    //await amazonClient.GetEligibleShippingServicesAsync("114-0198818-2192209");

                    //Console.WriteLine("🔹 fetching amazon product catalog items...");
                    //await amazonClient.GetAndSaveCatalogItemsByOrderItemIdAsync();

                    //Console.WriteLine("🔹 Fetching Amazon Orders Shipments Details...");
                    //await amazonClient.GetShipmentDetailsAsync("1");

                    //Console.WriteLine("🔹 Fetching Amazon Orders Report Details...");
                    //await amazonClient.GetReportsAsync();

                    //Console.WriteLine("🔹 Fetching Amazon Orders Create Report...");
                    //await amazonClient.CreateReportAsync();

                    //Console.WriteLine("🔹 Fetching Amazon Orders Test Report...");
                    //await amazonClient.TestReportAccess();

                    //Console.WriteLine("🔹 Fetching Amazon Orders Shipments Details with id...");
                    //await amazonClient.GetShipmentIdAsync();


                    //Console.WriteLine("🔹 Generating Shipping Label...");
                    //string shipmentId1 = await AmazonSPAPIClient.GenerateShippingLabelAsync("1");

                    //string shipmentId = await AmazonSPAPIClient.CreateShipmentAsync();
                    //if (!string.IsNullOrEmpty(shipmentId))
                    //{
                    //    await AmazonSPAPIClient.DownloadShippingLabelAsync(shipmentId);
                    //}

                    //if (!string.IsNullOrEmpty(shipmentId))
                    //{
                    //    Console.WriteLine("🔹 Downloading Shipping Label...");
                    //    await AmazonSPAPIClient.DownloadShippingLabelAsync(shipmentId);
                    //}
                    //else
                    //{
                    //    Console.WriteLine("❌ Failed to generate shipping label, skipping download.");
                    //}
                }

                //Console.WriteLine("🔹 Generating Shipping Label...");
                //string orderId = "ORDER_ID_HERE"; // Replace with real Order ID
               // string shipmentId = await AmazonSPAPIClient.GenerateShippingLabelAsync(orderId);

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken); // Runs every 30 mins
            }
        }

       

    }
}
