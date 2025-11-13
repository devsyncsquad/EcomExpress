using Amazon.Runtime.Internal.Auth;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WorkerServiceAWS.Data;
using WorkerServiceAWS.Model;
using static System.Net.Mime.MediaTypeNames;

namespace WorkerServiceAWS
{
    public class AmazonSPAPIClient
    {
        private static readonly string ApiBaseUrl = AmazonSPAPIConfig.ApiBaseUrl;

        private readonly ApplicationDbContext _context;

        public AmazonSPAPIClient(ApplicationDbContext context)
        {
            _context = context;
        }

        //public async Task GetOrdersAsync(Store store, DateTime? lastRunAt)
        //{
        //    var api = await _context.Apis
        //        .FirstOrDefaultAsync(a => a.MethodName == "GetOrdersAsync" && a.IncludeInSyncing == true);

        //    if (api == null)
        //    {
        //        Console.WriteLine("❌ API configuration for 'GetOrdersAsync' not found.");
        //        return;
        //    }

        //    var accessToken = await AmazonSPAPIAuthHelper.GetAccessTokenAsync(
        //        store.LAWClientId,
        //        store.LAWClientSecretId,
        //        store.RefreshToken
        //    );

        //    if (string.IsNullOrEmpty(accessToken))
        //    {
        //        Console.WriteLine($"❌ Access token failed for store {store.StoreName}");
        //        return;
        //    }

        //    var createdAfter = (lastRunAt ?? DateTime.UtcNow.AddDays(-30)).ToString("yyyy-MM-ddTHH:mm:ssZ");

        //    var apiPath = api.ApiUrl.Replace("{marketplaceId}", store.Marketplace).Replace("{createdAfter}", createdAfter);
        //    var requestUrl = $"{store.BaseUrl}{apiPath}";
        //    var request = new HttpRequestMessage(new HttpMethod(api.HttpMethod), requestUrl);
        //    request.Headers.Add("x-amz-access-token", accessToken);

        //    using var client = new HttpClient();
        //    var response = await client.SendAsync(request);
        //    var responseContent = await response.Content.ReadAsStringAsync();

        //    if (response.IsSuccessStatusCode)
        //    {
        //        Console.WriteLine($"✅ {store.StoreName} Orders Response:\n{responseContent}");

        //        var ordersData = JsonConvert.DeserializeObject<JObject>(responseContent);
        //        var ordersJArray = ordersData["payload"]?["Orders"] as JArray;
        //        var ordersList = new List<Order>();

        //        if (ordersJArray != null)
        //        {
        //            foreach (var item in ordersJArray)
        //            {
        //                var order = item.ToObject<Order>() ?? new Order();

        //                // Manual mappings
        //                order.BuyerEmail = item["BuyerInfo"]?["BuyerEmail"]?.ToString();
        //                order.Amount = item["OrderTotal"]?["Amount"]?.ToObject<decimal>();

        //                var shippingAddress = item["ShippingAddress"];
        //                if (shippingAddress != null)
        //                {
        //                    order.StateOrRegion = shippingAddress["StateOrRegion"]?.ToString();
        //                    order.City = shippingAddress["City"]?.ToString();
        //                    order.PostalCode = shippingAddress["PostalCode"]?.ToString();
        //                    order.CountryCode = shippingAddress["CountryCode"]?.ToString();
        //                }

        //                ordersList.Add(order);
        //            }
        //        }

        //        if (ordersList.Any())
        //        {
        //            Console.WriteLine($"📦 Found {ordersList.Count} orders for store {store.StoreName}");
        //            await SaveOrdersToDatabase(ordersList, store);
        //        }
        //        else
        //        {
        //            Console.WriteLine($"ℹ️ No orders found for store {store.StoreName}");
        //        }
        //    }
        //    else
        //    {
        //        Console.WriteLine($"❌ {store.StoreName} Error {response.StatusCode}:\n{responseContent}");
        //    }
        //}

        //public async Task GetOrderItemsAsync(Store store, DateTime latestRunTime)
        //{
        //    try
        //    {
        //        // Only fetch orders where LastUpdateDate >= latestRunTime
        //        var orders = await _context.Orders.Where(o => o.StoreId == store.StoreId && o.LastUpdateDate >= latestRunTime).ToListAsync();

        //        if (orders == null || !orders.Any())
        //        {
        //            Console.WriteLine("❌ No recently updated orders to process for items.");
        //            return;
        //        }

        //        foreach (var order in orders)
        //        {
        //            var api = await _context.Apis
        //                .FirstOrDefaultAsync(a => a.MethodName == "GetOrderItemsAsync" && a.IncludeInSyncing == true);

        //            if (api == null)
        //            {
        //                Console.WriteLine("❌ API configuration for 'GetOrderItemsAsync' not found.");
        //                continue;
        //            }

        //            var accessToken = await AmazonSPAPIAuthHelper.GetAccessTokenAsync(
        //                store.LAWClientId,
        //                store.LAWClientSecretId,
        //                store.RefreshToken
        //            );

        //            if (string.IsNullOrEmpty(accessToken))
        //            {
        //                Console.WriteLine($"❌ Access token failed for store {store.StoreName}");
        //                continue;
        //            }

        //            var apiPath = api.ApiUrl.Replace("{orderId}", order.AmazonOrderId);
        //            var requestUrl = $"{store.BaseUrl}{apiPath}";

        //            using var httpClient = new HttpClient();
        //            var request = new HttpRequestMessage(new HttpMethod(api.HttpMethod), requestUrl);
        //            request.Headers.Add("x-amz-access-token", accessToken);

        //            var response = await httpClient.SendAsync(request);
        //            var responseContent = await response.Content.ReadAsStringAsync();

        //            if (response.IsSuccessStatusCode)
        //            {
        //                Console.WriteLine($"✅ {store.StoreName} Orders items Response:\n{responseContent}");
        //                var orderItemsData = JsonConvert.DeserializeObject<JObject>(responseContent);
        //                var orderItemsArray = orderItemsData["payload"]?["OrderItems"] as JArray;

        //                if (orderItemsArray != null && orderItemsArray.Any())
        //                {
        //                    Console.WriteLine($"✅ {orderItemsArray.Count} items found for Order ID: {order.AmazonOrderId}");

        //                    foreach (var item in orderItemsArray)
        //                    {
        //                        var orderItem = new OrderItems
        //                        {
        //                            AmazonOrderId = orderItemsData["payload"]?["AmazonOrderId"]?.ToString(),
        //                            OrderItemId = item["OrderItemId"]?.ToString(),
        //                            ASIN = item["ASIN"]?.ToString(),
        //                            SellerSKU = item["SellerSKU"]?.ToString(),
        //                            Title = item["Title"]?.ToString(),
        //                            QuantityOrdered = item["QuantityOrdered"]?.ToObject<int?>() ?? 0,
        //                            TexCurrencyCode = item["ItemTax"]?["CurrencyCode"]?.ToString(),
        //                            TexAmount = item["ItemTax"]?["Amount"]?.ToObject<decimal?>(),
        //                            PriceCurrencyCode = item["ItemPrice"]?["CurrencyCode"]?.ToString(),
        //                            PriceAmount = item["ItemPrice"]?["Amount"]?.ToObject<decimal?>(),
        //                            Model = item["TaxCollection"]?["Model"]?.ToString(),
        //                            ResponsibleParty = item["TaxCollection"]?["ResponsibleParty"]?.ToString(),
        //                            NumberOfItems = item["ProductInfo"]?["NumberOfItems"]?.ToObject<int?>(),
        //                            IsBuyerRequestedCancel = item["BuyerRequestedCancel"]?["IsBuyerRequestedCancel"]?.ToString() == "true",
        //                            BuyerCancelReason = item["BuyerRequestedCancel"]?["BuyerCancelReason"]?.ToString(),
        //                            IsGift = item["IsGift"]?.ToString() == "true",
        //                            ConditionId = item["ConditionId"]?.ToString(),
        //                            ConditionSubtypeId = item["ConditionSubtypeId"]?.ToString(),
        //                            IsTransparency = item["IsTransparency"]?.ToObject<bool?>() ?? false,
        //                            CreatedAt = DateTime.UtcNow,
        //                        };
        //                        await SaveOrderItemsToDatabase(order.AmazonOrderId, new List<OrderItems> { orderItem });
        //                        //_context.OrderItems.Add(orderItem);
        //                    }

        //                    await _context.SaveChangesAsync();
        //                    Console.WriteLine($"✅ Order items saved for Order ID: {order.AmazonOrderId}");
        //                }
        //                else
        //                {
        //                    Console.WriteLine($"ℹ️ No items found for Order ID: {order.AmazonOrderId}");
        //                }
        //            }
        //            else
        //            {
        //                Console.WriteLine($"❌ Error fetching items for Order ID {order.AmazonOrderId}: {response.StatusCode}");
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"❌ Exception in GetOrderItemsAsync: {ex.Message}");
        //    }
        //}

        //public async Task GetCatalogItemsAsync(Store store, DateTime lastRunAt)
        //{
        //    try
        //    {
        //        var orderItems = await _context.OrderItems
        //            .Where(c => !string.IsNullOrEmpty(c.ASIN) && c.CreatedAt >= lastRunAt)
        //            .ToListAsync();

        //        if (orderItems == null || !orderItems.Any())
        //        {
        //            Console.WriteLine("❌ No new order items found for catalog sync.");
        //            return;
        //        }

        //        var api = await _context.Apis
        //            .FirstOrDefaultAsync(a => a.MethodName == "GetCatalogItemsAsync" && a.IncludeInSyncing == true);

        //        if (api == null)
        //        {
        //            Console.WriteLine("❌ API configuration for 'GetCatalogItemsAsync' not found.");
        //            return;
        //        }

        //        var accessToken = await AmazonSPAPIAuthHelper.GetAccessTokenAsync(
        //            store.LAWClientId,
        //            store.LAWClientSecretId,
        //            store.RefreshToken
        //        );

        //        if (string.IsNullOrEmpty(accessToken))
        //        {
        //            Console.WriteLine($"❌ Access token failed for store {store.StoreName}");
        //            return;
        //        }

        //        using var httpClient = new HttpClient();

        //        foreach (var item in orderItems)
        //        {
        //            string asin = item.ASIN;
        //            if (string.IsNullOrEmpty(asin)) continue;

        //            var apiPath = api.ApiUrl
        //                .Replace("{asin}", asin)
        //                .Replace("{marketplaceIds}", store.Marketplace);

        //            var requestUrl = $"{store.BaseUrl}{apiPath}";

        //            var request = new HttpRequestMessage(new HttpMethod(api.HttpMethod), requestUrl);
        //            request.Headers.Add("x-amz-access-token", accessToken);
        //            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        //            try
        //            {
        //                var response = await httpClient.SendAsync(request);
        //                var responseContent = await response.Content.ReadAsStringAsync();

        //                if (response.IsSuccessStatusCode)
        //                {
        //                    Console.WriteLine($"✅ {store.StoreName} Catalog Items Response:\n{responseContent}");
        //                    var catalogData = JsonConvert.DeserializeObject<JObject>(responseContent);
        //                    var items = catalogData?["items"]?.ToObject<JArray>();

        //                    if (items != null && items.Any())
        //                    {
        //                        foreach (var catalogItem in items)
        //                        {
        //                            var attributes = catalogItem["attributes"];
        //                            var summaries = catalogItem["summaries"]?.FirstOrDefault();
        //                            var images = catalogItem["images"]?.FirstOrDefault()?["images"];

        //                            var catalogItemId = catalogItem["catalogItemId"]?.ToString();
        //                            var catalogAsin = catalogItem["asin"]?.ToString();
        //                            var websiteShippingWeight_Unit = attributes?["website_shipping_weight"]?.FirstOrDefault()?["unit"]?.ToString();
        //                            var websiteShippingWeight_Value = attributes?["website_shipping_weight"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var variationTheme_Name = attributes?["variation_theme"]?.FirstOrDefault()?["name"]?.ToString();
        //                            var includedComponents = attributes?["included_components"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var skipOffer = attributes?["skip_offer"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var manufacturer = attributes?["manufacturer"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var ean = attributes?["externally_assigned_product_identifier"]?.FirstOrDefault(x => x["type"]?.ToString() == "ean")?["value"]?.ToString();
        //                            var upc = attributes?["externally_assigned_product_identifier"]?.FirstOrDefault(x => x["type"]?.ToString() == "upc")?["value"]?.ToString();
        //                            var modelName = attributes?["model_name"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var mervRating = attributes?["minimum_efficiency_reporting_value"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var bulletPoint1 = attributes?["bullet_point"]?.ElementAtOrDefault(0)?["value"]?.ToString();
        //                            var bulletPoint2 = attributes?["bullet_point"]?.ElementAtOrDefault(1)?["value"]?.ToString();
        //                            var bulletPoint3 = attributes?["bullet_point"]?.ElementAtOrDefault(2)?["value"]?.ToString();
        //                            var bulletPoint4 = attributes?["bullet_point"]?.ElementAtOrDefault(3)?["value"]?.ToString();
        //                            var itemDimension_Length = attributes?["item_dimensions"]?.FirstOrDefault()?["length"]?["value"]?.ToString();
        //                            var itemDimension_Width = attributes?["item_dimensions"]?.FirstOrDefault()?["width"]?["value"]?.ToString();
        //                            var itemDimension_Height = attributes?["item_dimensions"]?.FirstOrDefault()?["height"]?["value"]?.ToString();
        //                            var modelNumber = attributes?["model_number"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var productDescription = attributes?["product_description"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var brand = attributes?["brand"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var dGHzRegulation = attributes?["supplier_declared_dg_hz_regulation"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var unspscCode = attributes?["unspsc_code"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var itemName = attributes?["item_name"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var listPrice = attributes?["list_price"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var itemTypeKeyword = attributes?["item_type_keyword"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var productSiteLaunchDate = attributes?["product_site_launch_date"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var isOemAuthorized = attributes?["is_oem_authorized"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var numberOfItems = attributes?["number_of_items"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var compatibleDevices = attributes?["compatible_devices"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var material = attributes?["material"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var productGrade = attributes?["product_grade"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var warrantyDescription = attributes?["warranty_description"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var partNumber = attributes?["part_number"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var style = attributes?["style"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var unitCount = attributes?["unit_count"]?.FirstOrDefault()?["value"]?.ToString();
        //                            var unitCountType = attributes?["unit_count"]?.FirstOrDefault()?["type"]?["value"]?.ToString();
        //                            var itemThickness = attributes?["item_length_width_thickness"]?.FirstOrDefault()?["thickness"]?["value"]?.ToString();
        //                            var mainImageLink = images?.FirstOrDefault(img => img["variant"]?.ToString() == "MAIN")?["link"]?.ToString();
        //                            var adultProduct = summaries?["adultProduct"]?.ToString();
        //                            var autographed = summaries?["autographed"]?.ToString();
        //                            var memorabilia = summaries?["memorabilia"]?.ToString();
        //                            var browseClassification_DisplayName = summaries?["browseClassification"]?["displayName"]?.ToString();
        //                            var browseClassification_Id = summaries?["browseClassification"]?["classificationId"]?.ToString();
        //                            var itemClassification = summaries?["itemClassification"]?.ToString();
        //                            var manufacturerSummary = summaries?["manufacturer"]?.ToString();
        //                            var tradeInEligible = summaries?["tradeInEligible"]?.ToString();
        //                            var websiteDisplayGroup = summaries?["websiteDisplayGroup"]?.ToString();
        //                            var websiteDisplayGroupName = summaries?["websiteDisplayGroupName"]?.ToString();
        //                            var createdAt = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        //                            // correct this because i want to sav e 
        //                            await SaveCatalogItemToDatabase(catalogItem, asin, orderItem.OrderItemId);
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    Console.WriteLine($"❌ Catalog fetch error for ASIN: {asin}, StatusCode: {response.StatusCode}");
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                Console.WriteLine($"❌ Exception fetching catalog for ASIN: {asin}, Error: {ex.Message}");
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"❌ Exception in GetCatalogItemsByOrderItemsAsync: {ex.Message}");
        //    }
        //}

        // Private Methods For Save data in local Database...

        public async Task GetCatalogItemsAsync(Store store, DateTime lastRunAt)
        {
            try
            {
                var orderItems = await _context.OrderItems
                    .Where(c => !string.IsNullOrEmpty(c.ASIN) && c.CreatedAt >= lastRunAt)
                    .ToListAsync();

                if (orderItems == null || !orderItems.Any())
                {
                    Console.WriteLine("❌ No new order items found for catalog sync.");
                    return;
                }

                var api = await _context.Apis
                    .FirstOrDefaultAsync(a => a.MethodName == "GetCatalogItemsAsync" && a.IncludeInSyncing == true);

                if (api == null)
                {
                    Console.WriteLine("❌ API configuration for 'GetCatalogItemsAsync' not found.");
                    return;
                }

                var accessToken = await AmazonSPAPIAuthHelper.GetAccessTokenAsync(
                    store.LAWClientId,
                    store.LAWClientSecretId,
                    store.RefreshToken
                );

                if (string.IsNullOrEmpty(accessToken))
                {
                    Console.WriteLine($"❌ Access token failed for store {store.StoreName}");
                    return;
                }

                using var httpClient = new HttpClient();

                foreach (var item in orderItems)
                {
                    string asin = item.ASIN;
                    if (string.IsNullOrEmpty(asin)) continue;

                    var apiPath = api.ApiUrl
                        .Replace("{asin}", asin)
                        .Replace("{marketplaceIds}", store.Marketplace);

                    var requestUrl = $"{store.BaseUrl}{apiPath}";

                    var request = new HttpRequestMessage(new HttpMethod(api.HttpMethod), requestUrl);
                    request.Headers.Add("x-amz-access-token", accessToken);
                    request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    try
                    {
                        var response = await httpClient.SendAsync(request);
                        var responseContent = await response.Content.ReadAsStringAsync();
                        if (response.IsSuccessStatusCode)
                        {
                            Console.WriteLine($"✅ {store.StoreName} Catalog Items Response:\n{responseContent}");
                            var catalogData = JsonConvert.DeserializeObject<JObject>(responseContent);

                            if (catalogData != null)
                            {
                                // Loop through the response and save data to the database
                                var catalogItem = new CatalogItem
                                {
                                    catalogAsin = catalogData["asin"]?.ToString(),
                                    WebsiteShippingWeight_Unit = catalogData["attributes"]?["website_shipping_weight"]?[0]?["unit"]?.ToString(),
                                    WebsiteShippingWeight_Value = catalogData["attributes"]?["website_shipping_weight"]?[0]?["value"]?.ToString(),
                                    VariationTheme_Name = catalogData["attributes"]?["variation_theme"]?[0]?["name"]?.ToString(),
                                    IncludedComponents = catalogData["attributes"]?["included_components"]?[0]?["value"]?.ToString(),
                                    SkipOffer = catalogData["attributes"]?["skip_offer"]?[0]?["value"]?.ToObject<bool>(),
                                    Manufacturer = catalogData["attributes"]?["manufacturer"]?[0]?["value"]?.ToString(),
                                    Ean = catalogData["attributes"]?["externally_assigned_product_identifier"]?.FirstOrDefault(e => e["type"]?.ToString() == "ean")?["value"]?.ToString(),
                                    Upc = catalogData["attributes"]?["externally_assigned_product_identifier"]?.FirstOrDefault(e => e["type"]?.ToString() == "upc")?["value"]?.ToString(),
                                    ModelName = catalogData["attributes"]?["model_name"]?[0]?["value"]?.ToString(),
                                    MervRating = catalogData["attributes"]?["minimum_efficiency_reporting_value"]?[0]?["value"]?.ToObject<double>(),
                                    BulletPoint1 = catalogData["attributes"]?["bullet_point"]?[0]?["value"]?.ToString(),
                                    BulletPoint2 = catalogData["attributes"]?["bullet_point"]?[1]?["value"]?.ToString(),
                                    BulletPoint3 = catalogData["attributes"]?["bullet_point"]?[2]?["value"]?.ToString(),
                                    BulletPoint4 = catalogData["attributes"]?["bullet_point"]?[3]?["value"]?.ToString(),
                                    ItemDimension_Length = catalogData["attributes"]?["item_dimensions"]?[0]?["length"]?["value"]?.ToObject<double>(),
                                    ItemDimension_Width = catalogData["attributes"]?["item_dimensions"]?[0]?["width"]?["value"]?.ToObject<double>(),
                                    ItemDimension_Height = catalogData["attributes"]?["item_dimensions"]?[0]?["height"]?["value"]?.ToObject<double>(),
                                    ModelNumber = catalogData["attributes"]?["model_number"]?[0]?["value"]?.ToString(),
                                    ProductDescription = catalogData["attributes"]?["product_description"]?[0]?["value"]?.ToString(),
                                    Brand = catalogData["attributes"]?["brand"]?[0]?["value"]?.ToString(),
                                    DGHzRegulation = catalogData["attributes"]?["supplier_declared_dg_hz_regulation"]?[0]?["value"]?.ToString(),
                                    UnspscCode = catalogData["attributes"]?["unspsc_code"]?[0]?["value"]?.ToString(),
                                    ItemName = catalogData["attributes"]?["item_name"]?[0]?["value"]?.ToString(),
                                    ListPrice = catalogData["attributes"]?["list_price"]?[0]?["value"]?.ToObject<double>(),
                                    ItemTypeKeyword = catalogData["attributes"]?["item_type_keyword"]?[0]?["value"]?.ToString(),
                                    ProductSiteLaunchDate = catalogData["attributes"]?["product_site_launch_date"]?[0]?["value"]?.ToObject<DateTime>(),
                                    IsOemAuthorized = catalogData["attributes"]?["is_oem_authorized"]?[0]?["value"]?.ToObject<bool>(),
                                    NumberOfItems = catalogData["attributes"]?["number_of_items"]?[0]?["value"]?.ToObject<int>(),
                                    CompatibleDevices = catalogData["attributes"]?["compatible_devices"]?[0]?["value"]?.ToString(),
                                    Material = catalogData["attributes"]?["material"]?[0]?["value"]?.ToString(),
                                    ProductGrade = catalogData["attributes"]?["product_grade"]?[0]?["value"]?.ToString(),
                                    WarrantyDescription = catalogData["attributes"]?["warranty_description"]?[0]?["value"]?.ToString(),
                                    PartNumber = catalogData["attributes"]?["part_number"]?[0]?["value"]?.ToString(),
                                    Style = catalogData["attributes"]?["style"]?[0]?["value"]?.ToString(),
                                    UnitCount = catalogData["attributes"]?["unit_count"]?[0]?["value"]?.ToObject<double>(),
                                    UnitCountType = catalogData["attributes"]?["unit_count"]?[0]?["type"]?["value"]?.ToString(),
                                    ItemThickness = catalogData["attributes"]?["item_length_width_thickness"]?[0]?["thickness"]?["value"]?.ToObject<double>(),
                                    MainImageLink = catalogData["images"]?[0]?["images"]?[0]?["link"]?.ToString(),
                                    AdultProduct = catalogData["summaries"]?[0]?["adultProduct"]?.ToObject<bool>(),
                                    Autographed = catalogData["summaries"]?[0]?["autographed"]?.ToObject<bool>(),
                                    Memorabilia = catalogData["summaries"]?[0]?["memorabilia"]?.ToObject<bool>(),
                                    BrowseClassification_DisplayName = catalogData["summaries"]?[0]?["browseClassification"]?["displayName"]?.ToString(),
                                    BrowseClassification_Id = catalogData["summaries"]?[0]?["browseClassification"]?["classificationId"]?.ToString(),
                                    ItemClassification = catalogData["summaries"]?[0]?["itemClassification"]?.ToString(),
                                    ManufacturerSummary = catalogData["summaries"]?[0]?["manufacturerSummary"]?.ToString(),
                                    TradeInEligible = catalogData["summaries"]?[0]?["tradeInEligible"]?.ToObject<bool>(),
                                    WebsiteDisplayGroup = catalogData["summaries"]?[0]?["websiteDisplayGroup"]?.ToString(),
                                    WebsiteDisplayGroupName = catalogData["summaries"]?[0]?["websiteDisplayGroupName"]?.ToString(),
                                    CreatedAt = DateTime.UtcNow
                                };

                                // Add the catalog item to the database
                                _context.CatalogItems.Add(catalogItem);
                                await _context.SaveChangesAsync();
                                Console.WriteLine($"✅ Catalog item with ASIN {asin} saved successfully.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Error processing ASIN {item.ASIN}: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in GetCatalogItemsAsync: {ex.Message}");
            }
        }

        private async Task SaveOrdersToDatabase(List<Order> orders, Store store)
        {
            try
            {
                foreach (var order in orders)
                {
                    order.StoreId = store.StoreId;

                    var existingOrder = await _context.Orders
                        .FirstOrDefaultAsync(o => o.AmazonOrderId == order.AmazonOrderId);

                    if (existingOrder == null)
                    {
                        _context.Orders.Add(order);
                    }
                    else
                    {
                        // Update existing order details
                        existingOrder.BuyerEmail = order.BuyerEmail;
                        existingOrder.Name = order.Name;
                        existingOrder.PurchaseDate = order.PurchaseDate;
                        existingOrder.EarliestDeliveryDate = order.EarliestDeliveryDate;
                        existingOrder.EarliestShipDate = order.EarliestShipDate;
                        existingOrder.LatestShipDate = order.LatestShipDate;
                        existingOrder.LatestDeliveryDate = order.LatestDeliveryDate;
                        existingOrder.OrderStatus = order.OrderStatus;
                        existingOrder.SalesChannel = order.SalesChannel;
                        existingOrder.FulfillmentChannel = order.FulfillmentChannel;
                        existingOrder.NumberOfItemsShipped = order.NumberOfItemsShipped;
                        existingOrder.NumberOfItemsUnshipped = order.NumberOfItemsUnshipped;
                        existingOrder.OrderType = order.OrderType;
                        existingOrder.IsPremiumOrder = order.IsPremiumOrder;
                        existingOrder.IsPrime = order.IsPrime;
                        existingOrder.HasRegulatedItems = order.HasRegulatedItems;
                        existingOrder.IsReplacementOrder = order.IsReplacementOrder;
                        existingOrder.MarketplaceId = order.MarketplaceId;
                        existingOrder.PaymentMethod = order.PaymentMethod;
                        existingOrder.ShipServiceLevel = order.ShipServiceLevel;
                        existingOrder.ShipmentServiceLevelCategory = order.ShipmentServiceLevelCategory;
                        existingOrder.Amount = order.Amount;
                        existingOrder.LastUpdateDate = order.LastUpdateDate;
                        existingOrder.StateOrRegion = order.StateOrRegion;
                        existingOrder.City = order.City;
                        existingOrder.PostalCode = order.PostalCode;
                        existingOrder.CountryCode = order.CountryCode;
                        existingOrder.AddressLine1 = order.AddressLine1;
                        //existingOrder.StoreId = store.StoreId;
                    }
                }

                int changes = await _context.SaveChangesAsync();
                Console.WriteLine($"{changes} Orders saved to database.");
            }
            catch (Exception dbEx)
            {
                Console.WriteLine($"❌ Database Save Error: {dbEx.Message}");
            }
        }

        private async Task SaveOrderItemsToDatabase(string orderId, List<OrderItems> orderItems)
        {
            try
            {
                foreach (var item in orderItems)
                {
                    var existingItem = await _context.OrderItems.FirstOrDefaultAsync(i => i.OrderItemId == item.OrderItemId);

                    if (existingItem == null)
                    {
                        item.AmazonOrderId = orderId;
                        _context.OrderItems.Add(item);
                    }
                    else
                    {
                        Console.WriteLine("Already exit item");
                    }
                }

                int changes = await _context.SaveChangesAsync();
                Console.WriteLine($"{changes} Order Items saved for Order ID: {orderId}");
            }
            catch (Exception dbEx)
            {
                Console.WriteLine($"❌ Database Save Error for Order ID {orderId}: {dbEx.Message}");
            }
        }

        //private async Task SaveCatalogItemToDatabase(JToken catalogItem, string asin, string orderItemId)
        //{
        //    try
        //    {
        //        var existing = await _context.CatalogItems.FirstOrDefaultAsync(c => c.catalogAsin == asin);
        //        if (existing != null)
        //        {
        //            Console.WriteLine($"ℹ️ CatalogItem already exists for ASIN: {asin}");
        //            return;
        //        }

        //        var catalogEntity = new CatalogItem
        //        {
        //            catalogAsin = asin,
        //            OrderItemId = orderItemId,
        //            Title = catalogItem["summaries"]?.FirstOrDefault()?["itemName"]?.ToString(),
        //            Brand = catalogItem["summaries"]?.FirstOrDefault()?["brand"]?.ToString(),
        //            Manufacturer = catalogItem["summaries"]?.FirstOrDefault()?["manufacturer"]?.ToString(),
        //            ImageUrl = catalogItem["images"]?.FirstOrDefault()?["images"]?.FirstOrDefault()?["link"]?.ToString(),
        //            CreatedAt = DateTime.UtcNow
        //        };

        //        _context.CatalogItems.Add(catalogEntity);
        //        await _context.SaveChangesAsync();
        //        Console.WriteLine($"✅ Catalog saved for ASIN: {asin}");
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"❌ Error saving catalog for ASIN: {asin} - {ex.Message}");
        //    }
        //}

        

        //All Orders

        //public async Task GetSandboxOrdersAsync()
        //{
        //    string accessToken = await AmazonSPAPIAuthHelper.GetAccessTokenAsync();
        //    using var httpClient = new HttpClient();
        //    string createdAfter = DateTime.UtcNow.AddDays(-7).ToString("yyyy-MM-ddTHH:mm:ssZ"); // Fetch orders from the past 7 days
        //    var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiBaseUrl}/orders/v0/orders?MarketplaceIds=ATVPDKIKX0DER&CreatedAfter={createdAfter}");
        //    request.Headers.Add("x-amz-access-token", accessToken);
        //    var response = await httpClient.SendAsync(request);
        //    var responseContent = await response.Content.ReadAsStringAsync();
        //    if (response.IsSuccessStatusCode)
        //    {
        //        Console.WriteLine(JsonConvert.SerializeObject(JsonConvert.DeserializeObject(responseContent), Formatting.Indented));
        //        dynamic orders = JsonConvert.DeserializeObject(responseContent);
        //    }
        //    else
        //    {
        //        Console.WriteLine($"Error: {response.StatusCode}, {responseContent}");
        //    }
        //}

        public async Task GetSandboxOrdersAsync()
        {
            string accessToken = await AmazonSPAPIAuthHelper.GetAccessTokenAsync();
             
            using var httpClient = new HttpClient();
            string createdAfter = DateTime.UtcNow.AddDays(-30).ToString("yyyy-MM-ddTHH:mm:ssZ");

            var request = new HttpRequestMessage(HttpMethod.Get,
                $"{ApiBaseUrl}/orders/v0/orders?MarketplaceIds=ATVPDKIKX0DER&CreatedAfter={createdAfter}");


            request.Headers.Add("x-amz-access-token", accessToken);

            var response = await httpClient.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine(JsonConvert.SerializeObject(JsonConvert.DeserializeObject(responseContent), Formatting.Indented));

                var ordersData = JsonConvert.DeserializeObject<JObject>(responseContent);
                var ordersList = ordersData["payload"]?["Orders"]?.ToObject<List<Order>>();
                if (ordersList != null && ordersList.Any())
                {
                    Console.WriteLine($"Found {ordersList.Count} orders, processing...");
                    //await SaveOrdersToDatabase(ordersList);
                }
                else
                {
                    Console.WriteLine("No 'Orders' found in API response.");
                }
            }
            else
            {
                Console.WriteLine($"Error: {response.StatusCode}, {responseContent}");
            }
        }

        public async Task GetAndSaveOrderItems(string orderId)
        {
            try
            {
                string accessToken = await AmazonSPAPIAuthHelper.GetAccessTokenAsync();

                using var httpClient = new HttpClient();
                var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiBaseUrl}/orders/v0/orders/{orderId}/orderItems");

                request.Headers.Add("x-amz-access-token", accessToken);

                var response = await httpClient.SendAsync(request);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine(JsonConvert.SerializeObject(JsonConvert.DeserializeObject(responseContent), Formatting.Indented));

                    var orderItemsData = JsonConvert.DeserializeObject<JObject>(responseContent);
                    var orderItemsList = orderItemsData["payload"]?["OrderItems"]?.ToObject<List<OrderItems>>();

                    if (orderItemsList != null && orderItemsList.Any())
                    {
                        Console.WriteLine($"\n✅ Found {orderItemsList.Count} item(s) for Order ID: {orderId}");
                        //await SaveOrderItemsToDatabase(orderId, orderItemsList);
                    }
                    else
                    {
                        Console.WriteLine($"No order items found for Order ID: {orderId}");
                    }
                }
                else
                {
                    Console.WriteLine($"Error fetching order items for Order ID {orderId}: {response.StatusCode}, {responseContent}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error processing order {orderId}: {ex.Message}");
            }
        }

        public async Task GetBuyerInfoAsync(string amazonOrderId)
        {
            string accessToken = await AmazonSPAPIAuthHelper.GetAccessTokenAsync();

            using var httpClient = new HttpClient();

            var request = new HttpRequestMessage(HttpMethod.Get,
                $"{ApiBaseUrl}/orders/v0/orders/{amazonOrderId}/buyerInfo");

            request.Headers.Add("x-amz-access-token", accessToken);

            var response = await httpClient.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("✅ Buyer Info Fetched Successfully:");
                Console.WriteLine(JsonConvert.SerializeObject(JsonConvert.DeserializeObject(responseContent), Formatting.Indented));

                var buyerData = JsonConvert.DeserializeObject<JObject>(responseContent)?["payload"];
                if (buyerData != null)
                {
                    string email = buyerData["BuyerInfo"]?["BuyerEmail"]?.ToString();
                    string name = buyerData["BuyerInfo"]?["BuyerName"]?.ToString();

                    Console.WriteLine($"📧 Email: {email}");
                    Console.WriteLine($"👤 Name: {name}");

                    // Save to DB if needed
                    // await SaveBuyerInfoToDatabase(amazonOrderId, email, name);
                }
                else
                {
                    Console.WriteLine("No 'BuyerInfo' found in API response.");
                }
            }
            else
            {
                Console.WriteLine($"❌ Error Fetching Buyer Info: {response.StatusCode}, {responseContent}");
            }
        }

        

        public async Task<string> GenerateShippingLabelAsync(string orderId)
        {
            string accessToken = await AmazonSPAPIAuthHelper.GetAccessTokenAsync();
            string requestUrl = $"{AmazonSPAPIConfig.ApiBaseUrl}/shipping/v2/shipments";

            var shippingRequest = new
            {
                clientReferenceId = Guid.NewGuid().ToString("N").Substring(0, 12),
                shipTo = new
                {
                    name = "John Doe",
                    addressLine1 = "1600 Pennsylvania Ave NW",
                    city = "Washington",
                    postalCode = "20500",
                    countryCode = "US"
                },
                shipFrom = new
                {
                    name = "Amazon Fulfillment Center",
                    addressLine1 = "410 Terry Ave N",
                    city = "Seattle",
                    postalCode = "98109",
                    countryCode = "US"
                },
                containers = new[]
                {
                new
                {
                    containerType = "PACKAGE",
                    containerReferenceId = "ContainerRefId-01",
                    items = new[]
                    {
                        new
                        {
                            title = "Wireless Mouse",
                            quantity = 2,
                            unitPrice = new { unit = "USD", value = 19.99 },
                            unitWeight = new { unit = "lb", value = 0.5 }
                        }
                    },
                    dimensions = new { height = 12, length = 36, width = 15, unit = "CM" },
                    weight = new { unit = "lb", value = 1.0 },
                    value = new { unit = "USD", value = 39.98 }
                }
            },
                serviceType = "Amazon Shipping Ground",
                labelSpecifications = new
                {
                    format = "PDF",
                    labelStockSize = "4x6"
                },
                orderId = orderId
            };

            var requestJson = JsonConvert.SerializeObject(shippingRequest, Formatting.Indented);
            var request = new HttpRequestMessage(HttpMethod.Post, requestUrl)
            {
                Content = new StringContent(requestJson, Encoding.UTF8, "application/json")
            };

            request.Headers.Add("x-amz-access-token", accessToken);
            //request.Headers.Add("host", new Uri(requestUrl).Host);

            //// ✍️ Sign the request
            //AwsSignatureHelper.SignRequest(
            //    request,
            //    service: "execute-api",
            //    region: "us-east-1",
            //    accessKey: AmazonSPAPIConfig.AWSAccessKey,
            //    secretKey: AmazonSPAPIConfig.AWSSecretKey
            //);

            try
            {
                using var httpClient = new HttpClient();
                var response = await httpClient.SendAsync(request);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    dynamic jsonResponse = JsonConvert.DeserializeObject(responseContent);
                    string shipmentId = jsonResponse.shipmentId;
                    Console.WriteLine($"✅ Shipping Label Generated! Shipment ID: {shipmentId}");
                    return shipmentId;
                }
                else
                {
                    Console.WriteLine($"❌ Error Generating Shipping Label: {response.StatusCode}, {responseContent}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Exception: {ex.Message}");
                return null;
            }
        }

        public async Task GetEligibleShippingServicesAsync(string amazonOrderId)
        {
            string accessToken = await AmazonSPAPIAuthHelper.GetAccessTokenAsync();

            using var httpClient = new HttpClient();

            var payload = new
            {
                AmazonOrderId = amazonOrderId,
                ShipFromAddress = new
                {
                    Name = "",
                    AddressLine1 = "",
                    City = "Richmond",
                    StateOrRegion = "TX",
                    PostalCode = "77406",
                    CountryCode = "US"
                },
                PackageDimensions = new
                {
                    Length = 18,
                    Width = 20,
                    Height = 1,
                    Unit = "inches"
                },
                Weight = new
                {
                    Value = 1.5,
                    Unit = "pounds"
                },
                ShippingServiceOptions = new
                {
                    DeliveryExperience = "DeliveryConfirmationWithoutSignature",
                    CarrierWillPickUp = false,
                    DeclaredValue = new
                    {
                        CurrencyCode = "USD",
                        Amount = 24.83
                    }
                }
            };

            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiBaseUrl}/mfn/v0/eligibleShippingServices");
            request.Headers.Add("x-amz-access-token", accessToken);
            request.Content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

            var response = await httpClient.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("\n✅ Eligible Shipping Services Retrieved:");
                Console.WriteLine(JsonConvert.SerializeObject(JsonConvert.DeserializeObject(responseContent), Formatting.Indented));
                // Extract ShippingServiceId from payload for next step
            }
            else
            {
                Console.WriteLine($"❌ Error fetching eligible shipping services: {response.StatusCode}, {responseContent}");
            }
        }

        // Find All Order Items on the base of Async Orders Ids
        //public async Task GetOrderItemsForExistingOrdersAsync()
        //{
        //    try
        //    {
        //        // Step 1: Get all order IDs from the database
        //        var orderIds = await _context.Orders.Select(o => o.AmazonOrderId).ToListAsync();

        //        if (!orderIds.Any())
        //        {
        //            Console.WriteLine("No orders found in the database.");
        //            return;
        //        }

        //        Console.WriteLine($"Fetching order items for {orderIds.Count} orders...");

        //        // Step 2: Iterate over each order ID and fetch order items
        //        foreach (var orderId in orderIds)
        //        {
        //            await GetAndSaveOrderItems(orderId);
        //        }

        //        Console.WriteLine("Order items fetching and saving completed.");
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"❌ Error in fetching order items: {ex.Message}");
        //    }
        //}

        //private async Task GetAndSaveOrderItems(string orderId)
        //{
        //    try
        //    {
        //        string accessToken = await AmazonSPAPIAuthHelper.GetAccessTokenAsync();

        //        using var httpClient = new HttpClient();
        //        var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiBaseUrl}/orders/v0/orders/{orderId}/orderItems");

        //        request.Headers.Add("x-amz-access-token", accessToken);

        //        var response = await httpClient.SendAsync(request);
        //        var responseContent = await response.Content.ReadAsStringAsync();

        //        if (response.IsSuccessStatusCode)
        //        {
        //            var orderItemsData = JsonConvert.DeserializeObject<JObject>(responseContent);
        //            var orderItemsList = orderItemsData["payload"]?["OrderItems"]?.ToObject<List<OrderItemModel>>();

        //            if (orderItemsList != null && orderItemsList.Any())
        //            {
        //                Console.WriteLine($"\n✅ Found {orderItemsList.Count} item(s) for Order ID: {orderId}");
        //                await SaveOrderItemsToDatabase(orderId, orderItemsList);
        //            }
        //            else
        //            {
        //                Console.WriteLine($"No order items found for Order ID: {orderId}");
        //            }
        //        }
        //        else
        //        {
        //            Console.WriteLine($"Error fetching order items for Order ID {orderId}: {response.StatusCode}, {responseContent}");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($" Error processing order {orderId}: {ex.Message}");
        //    }
        //}

        //private async Task SaveOrderItemsToDatabase(string orderId, List<OrderItemModel> orderItems)
        //{
        //    try
        //    {
        //        foreach (var item in orderItems)
        //        {
        //            var existingItem = await _context.OrderItemModel.FirstOrDefaultAsync(i => i.OrderItemId == item.OrderItemId);

        //            if (existingItem == null)
        //            {
        //                item.AmazonOrderId = orderId;
        //                _context.OrderItemModel.Add(item);
        //            }
        //            else
        //            {
        //                Console.WriteLine("Already exit item");
        //            }
        //        }

        //        int changes = await _context.SaveChangesAsync();
        //        Console.WriteLine($"{changes} Order Items saved for Order ID: {orderId}");
        //    }
        //    catch (Exception dbEx)
        //    {
        //        Console.WriteLine($"❌ Database Save Error for Order ID {orderId}: {dbEx.Message}");
        //    }
        //}

        //// Find All Catalog Items on the base of Order Items
        //public async Task GetAndSaveCatalogItemsByOrderItemIdAsync()
        //{
        //    string accessToken = await AmazonSPAPIAuthHelper.GetAccessTokenAsync();
        //    using var httpClient = new HttpClient();

        //    // Retrieve saved OrderItemIds and ASINs from the database
        //    List<OrderItemModel> orderItems = _context.OrderItemModel
        //        .Where(o => !string.IsNullOrEmpty(o.ASIN))
        //        .ToList();

        //    if (orderItems.Count == 0)
        //    {
        //        Console.WriteLine("No order items found in the database.");
        //        return;
        //    }

        //    foreach (var item in orderItems)
        //    {
        //        string orderItemId = item.OrderItemId;
        //        string asin = item.ASIN;
        //        string title = item.Title;

        //        Console.WriteLine($"Processing OrderItemId: {orderItemId}, ASIN: {asin}");

        //        if (string.IsNullOrEmpty(asin))
        //        {
        //            Console.WriteLine($"Skipping OrderItemId: {orderItemId} due to missing ASIN.");
        //            continue;
        //        }

        //        string requestUrl = $"{ApiBaseUrl}/catalog/2022-04-01/items?marketplaceIds=ATVPDKIKX0DER&keywords={asin}&includedData=attributes,summaries,images";

        //        var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
        //        request.Headers.Add("x-amz-access-token", accessToken);
        //        request.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

        //        try
        //        {
        //            var response = await httpClient.SendAsync(request);
        //            var responseContent = await response.Content.ReadAsStringAsync();

        //            Console.WriteLine($"Catalog Data for ASIN: {asin}");

        //            if (response.IsSuccessStatusCode)
        //            {
        //                var itemsData = JsonConvert.DeserializeObject<JObject>(responseContent);
        //                var items = itemsData?["items"]?.ToObject<JArray>();


        //                if (items != null && items.Count > 0)
        //                {
        //                    foreach (var catalogItem in items)
        //                    {
        //                        Console.WriteLine(catalogItem.ToString(Formatting.Indented));
        //                        SaveCatalogItemToDatabase(catalogItem);
        //                        SaveCatalogAttributes(catalogItem);
        //                    }
        //                    Console.WriteLine($"Catalog data saved for OrderItemId: {orderItemId}");
        //                }
        //                else
        //                {
        //                    Console.WriteLine($"No catalog records found for OrderItemId: {orderItemId}");
        //                }
        //            }
        //            else
        //            {
        //                Console.WriteLine($"Error fetching catalog for OrderItemId: {orderItemId} - {response.StatusCode}");
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            Console.WriteLine($"Error fetching catalog for OrderItemId: {orderItemId} - {ex.Message}");
        //        }
        //    }
        //}

        //private void SaveCatalogItemToDatabase(JToken item)
        //{
        //    string asin = item["asin"]?.ToString();

        //    var existingItem = _context.CatalogItems.FirstOrDefault(c => c.ASIN == asin);
        //    if (existingItem != null)
        //    {
        //        Console.WriteLine($"Skipping duplicate ASIN: {existingItem.ASIN}");
        //        return;
        //    }

        //    var images = item["images"]?[0]?["images"];
        //    string imagesJson = images != null ? JsonConvert.SerializeObject(images) : null;

        //    var catalogItem = new CatalogItem
        //    {
        //        ASIN = asin,
        //        Brand = item["summaries"]?[0]?["brand"]?.ToString(),
        //        ItemName = item["summaries"]?[0]?["itemName"]?.ToString(),
        //        ModelNumber = item["summaries"]?[0]?["modelNumber"]?.ToString(),
        //        Manufacturer = item["summaries"]?[0]?["manufacturer"]?.ToString(),
        //        PartNumber = item["summaries"]?[0]?["partNumber"]?.ToString(),
        //        Color = item["summaries"]?[0]?["color"]?.ToString(),
        //        Size = item["summaries"]?[0]?["size"]?.ToString(),
        //        Style = item["summaries"]?[0]?["style"]?.ToString(),
        //        ReleaseDate = item["summaries"]?[0]?["releaseDate"]?.ToObject<DateTime?>(),
        //        PackageQuantity = item["summaries"]?[0]?["packageQuantity"]?.ToObject<int?>(),
        //        ItemClassification = item["summaries"]?[0]?["itemClassification"]?.ToString(),
        //        TradeInEligible = item["summaries"]?[0]?["tradeInEligible"]?.ToString() == "true",
        //        WebsiteDisplayGroup = item["summaries"]?[0]?["websiteDisplayGroup"]?.ToString(),
        //        WebsiteDisplayGroupName = item["summaries"]?[0]?["websiteDisplayGroupName"]?.ToString(),
        //        MarketplaceId = item["summaries"]?[0]?["marketplaceId"]?.ToString(),
        //        AdultProduct = item["summaries"]?[0]?["adultProduct"]?.ToString() == "true",
        //        Autographed = item["summaries"]?[0]?["autographed"]?.ToString() == "true",
        //        Memorabilia = item["summaries"]?[0]?["memorabilia"]?.ToString() == "true",
        //        Images = imagesJson,
        //        CreatedAt = DateTime.UtcNow
        //    };

        //    _context.CatalogItems.Add(catalogItem);
        //    _context.SaveChanges();
        //    Console.WriteLine($"Saved item: {catalogItem.ItemName}");
        //}

        //private void SaveCatalogAttributes(JToken item)
        //{
        //    string asin = item["asin"]?.ToString();
        //    var attributes = item["attributes"];

        //    if (attributes != null)
        //    {
        //        foreach (var attribute in attributes.Children<JProperty>())
        //        {
        //            var catalogAttribute = new CatalogAttribute
        //            {
        //                ASIN = asin,
        //                AttributeKey = attribute.Name,
        //                AttributeValue = attribute.Value.ToString(),
        //                MarketplaceId = item["summaries"]?[0]?["marketplaceId"]?.ToString()
        //            };

        //            _context.CatalogAttributes.Add(catalogAttribute);
        //        }
        //        _context.SaveChanges();
        //        Console.WriteLine($"Saved {attributes.Count()} attributes for ASIN: {asin}");
        //    }
        //}

        //// Shipment by Address by order id 
        //public async Task GetShipmentDetailsAsync(string orderId)
        //{
        //    orderId = "113-5098903-9905808";
        //    string accessToken = await AmazonSPAPIAuthHelper.GetAccessTokenAsync();

        //    using var httpClient = new HttpClient();
        //    string requestUrl = $"{ApiBaseUrl}/orders/v0/orders/{orderId}/address";

        //    var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
        //    request.Headers.Add("x-amz-access-token", accessToken);
        //    request.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

        //    var response = await httpClient.SendAsync(request);
        //    var responseContent = await response.Content.ReadAsStringAsync();

        //    if (response.IsSuccessStatusCode)
        //    {
        //        Console.WriteLine($"✅ Shipment Order Details Fetched Successfully:\n{responseContent}");
        //    }
        //    else
        //    {
        //        Console.WriteLine($"❌ Error fetching shipment details: {response.StatusCode}, {responseContent}");
        //    }
        //}

        //public async Task GetShipmentIdAsync()
        //{
        //    Console.WriteLine("🚀 Fetching Amazon Shipments...");

        //    string accessToken = await AmazonSPAPIAuthHelper.GetAccessTokenAsync();

        //    using var httpClient = new HttpClient();
        //    string requestUrl = $"{ApiBaseUrl}/shipping/v2/shipments?MarketplaceIds=ATVPDKIKX0DER&createdAfter=2024-03-01T00:00:00Z";

        //    var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
        //    request.Headers.Add("x-amz-access-token", accessToken);
        //    request.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

        //    var response = await httpClient.SendAsync(request);
        //    var responseContent = await response.Content.ReadAsStringAsync();

        //    if (response.IsSuccessStatusCode)
        //    {
        //        Console.WriteLine($"✅ Shipments Fetched Successfully:\n{responseContent}");
        //    }
        //    else
        //    {
        //        Console.WriteLine($"❌ Error fetching shipments: {response.StatusCode}, {responseContent}");
        //    }
        //}

        //// Try Shipment Order Details by ElegibleService 
        //public async Task<string?> GetEligibleShippingServicesAsync(string amazonOrderId, string orderItemId)
        //{
        //    amazonOrderId = "113-5098903-9905808";
        //    orderItemId = "122787239668681";
        //    string accessToken = await AmazonSPAPIAuthHelper.GetAccessTokenAsync();

        //    using var httpClient = new HttpClient();
        //    var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiBaseUrl}/mfn/v0/shipments{amazonOrderId}, {orderItemId}");

        //    request.Headers.Add("x-amz-access-token", accessToken);
        //    request.Content = new StringContent(JsonConvert.SerializeObject(new
        //    {
        //       //not pass here 
        //    }), Encoding.UTF8, "application/json");

        //    var response = await httpClient.SendAsync(request);
        //    var responseContent = await response.Content.ReadAsStringAsync();

        //    if (response.IsSuccessStatusCode)
        //    {
        //        var shippingServices = JsonConvert.DeserializeObject<JObject>(responseContent);
        //        Console.WriteLine(shippingServices);
        //        var shippingServiceId = shippingServices["payload"]?["ShippingServiceList"]?.First()?["ShippingServiceId"]?.ToString();
        //        return shippingServiceId;
        //    }
        //    else
        //    {
        //        Console.WriteLine($"Error: {response.StatusCode}, {responseContent}");
        //    }

        //    return null;
        //}

        //public async Task<string?> GetMFNShipmentIdAsync(string amazonOrderId, string orderItemId)
        //{
        //    try
        //    {
        //        string accessToken = await AmazonSPAPIAuthHelper.GetAccessTokenAsync();

        //        using var httpClient = new HttpClient();
        //        var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiBaseUrl}/mfn/v0/eligibleShippingServices");

        //        request.Headers.Add("x-amz-access-token", accessToken);
        //        request.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

        //        var requestBody = new
        //        {
        //            AmazonOrderId = amazonOrderId,
        //            ItemList = new List<object>
        //            {
        //                new { OrderItemId = orderItemId, Quantity = 1 }
        //            }
        //        };

        //        var jsonBody = JsonConvert.SerializeObject(requestBody, Formatting.None, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
        //        Console.WriteLine(jsonBody);
        //        //string jsonBody = JsonConvert.SerializeObject(requestBody);
        //        request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

        //        // Sending Request
        //        var response = await httpClient.SendAsync(request);
        //        var responseContent = await response.Content.ReadAsStringAsync();

        //        if (response.IsSuccessStatusCode)
        //        {
        //            var shippingServices = JsonConvert.DeserializeObject<JObject>(responseContent);
        //            Console.WriteLine("Shipping Services Response:");
        //            Console.WriteLine(shippingServices);

        //            // Extract the correct Shipment ID
        //            var shipmentId = shippingServices["payload"]?["ShippingServiceList"]?.First()?["ShipmentId"]?.ToString();
        //            return shipmentId;
        //        }
        //        else
        //        {
        //            Console.WriteLine($"Error: {response.StatusCode}, {responseContent}");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Exception Occurred: {ex.Message}");
        //    }

        //    return null;
        //}

        //// Reports 
        //public async Task GetReportsAsync()
        //{
        //    Console.WriteLine("🚀 Fetching Amazon Reports...");

        //    string accessToken = await AmazonSPAPIAuthHelper.GetAccessTokenAsync();

        //    using var httpClient = new HttpClient();
        //    string requestUrl = $"{ApiBaseUrl}/reports/2021-06-30/reports?reportTypes=GET_FLAT_FILE_ORDERS_DATA"; // FIXED

        //    var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
        //    request.Headers.Add("x-amz-access-token", accessToken);
        //    request.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

        //    var response = await httpClient.SendAsync(request);
        //    var responseContent = await response.Content.ReadAsStringAsync();

        //    if (response.IsSuccessStatusCode)
        //    {
        //        Console.WriteLine($"✅ Reports Fetched Successfully:\n{responseContent}");
        //    }
        //    else
        //    {
        //        Console.WriteLine($"❌ Error fetching reports: {response.StatusCode}, {responseContent}");
        //    }
        //}

        //public async Task CreateReportAsync()
        //{
        //    Console.WriteLine("🚀 Creating Amazon Report...");

        //    string accessToken = await AmazonSPAPIAuthHelper.GetAccessTokenAsync();

        //    using var httpClient = new HttpClient();
        //    string requestUrl = $"{ApiBaseUrl}/reports/2021-06-30/reports";

        //    var requestBody = new
        //    {
        //        reportType = "GET_FLAT_FILE_ORDERS_DATA", // Change as needed
        //        marketplaceIds = new[] { "ATVPDKIKX0DER" }, // US Marketplace
        //        dataStartTime = "2024-03-01T00:00:00Z"
        //    };

        //    string jsonBody = System.Text.Json.JsonSerializer.Serialize(requestBody);
        //    var request = new HttpRequestMessage(HttpMethod.Post, requestUrl);
        //    request.Headers.Add("x-amz-access-token", accessToken);
        //    request.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        //    request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

        //    // 🔹 Add Content-Length Header (sometimes required)
        //    request.Content.Headers.ContentLength = jsonBody.Length;

        //    var response = await httpClient.SendAsync(request);
        //    var responseContent = await response.Content.ReadAsStringAsync();

        //    if (response.IsSuccessStatusCode)
        //    {
        //        Console.WriteLine($"✅ Report Created Successfully:\n{responseContent}");
        //    }
        //    else
        //    {
        //        Console.WriteLine($"❌ Error creating report: {response.StatusCode}, {responseContent}");
        //    }
        //}

        //public async Task TestReportAccess()
        //{
        //    string accessToken = await AmazonSPAPIAuthHelper.GetAccessTokenAsync();
        //    using var httpClient = new HttpClient();

        //    string testUrl = $"{ApiBaseUrl}/authorization/v1/authorizationCode?sellingPartnerId=SELLER_ID";

        //    var request = new HttpRequestMessage(HttpMethod.Get, testUrl);
        //    request.Headers.Add("x-amz-access-token", accessToken);
        //    request.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

        //    var response = await httpClient.SendAsync(request);
        //    var responseContent = await response.Content.ReadAsStringAsync();

        //    Console.WriteLine($"🔎 Test Response: {response.StatusCode}, {responseContent}");
        //}

        ////Shippments      
        //public static async Task<string> GenerateShippingLabelAsync(string orderId)
        //{
        //    orderId = "902-3159896-1390911";
        //    string accessToken = await AmazonSPAPIAuthHelper.GetAccessTokenAsync();
        //    using var httpClient = new HttpClient();

        //    string requestUrl = $"{ApiBaseUrl}/shipping/v2/shipments";

        //    var shippingRequest = new
        //    {
        //        clientReferenceId = Guid.NewGuid().ToString("N").Substring(0, 12),

        //        shipTo = new
        //        {
        //            name = "John Doe",
        //            addressLine1 = "1600 Pennsylvania Ave NW",
        //            city = "Washington",
        //            postalCode = "20500",
        //            countryCode = "US"
        //        },

        //        shipFrom = new
        //        {
        //            name = "Amazon Fulfillment Center",
        //            addressLine1 = "410 Terry Ave N",
        //            city = "Seattle",
        //            postalCode = "98109",
        //            countryCode = "US"
        //        },

        //        containers = new[]
        //        {
        //    new
        //    {
        //        containerType = "PACKAGE",
        //        containerReferenceId = "ContainerRefId-01",

        //        items = new[]
        //        {
        //            new
        //            {
        //                title = "Wireless Mouse",
        //                quantity = 2,
        //                unitPrice = new { unit = "USD", value = 19.99 },
        //                unitWeight = new { unit = "lb", value = 0.5 }
        //            }
        //        },

        //        dimensions = new
        //        {
        //            height = 12,
        //            length = 36,
        //            width = 15,
        //            unit = "CM"
        //        },

        //        weight = new
        //        {
        //            unit = "lb",
        //            value = 1.0
        //        },

        //        value = new
        //        {
        //            unit = "USD",
        //            value = 39.98
        //        }
        //    }
        //},

        //        serviceType = "Amazon Shipping Ground",

        //        labelSpecifications = new
        //        {
        //            format = "PDF",
        //            labelStockSize = "4x6"
        //        },

        //        orderId = orderId
        //    };

        //    var requestJson = JsonConvert.SerializeObject(shippingRequest, Formatting.Indented);
        //    Console.WriteLine("📌 Sending JSON Request:\n" + requestJson);

        //    var request = new HttpRequestMessage(HttpMethod.Post, requestUrl)
        //    {
        //        Content = new StringContent(requestJson, Encoding.UTF8, "application/json")
        //    };

        //    request.Headers.Add("x-amz-access-token", accessToken);

        //    try
        //    {
        //        var response = await httpClient.SendAsync(request);
        //        var responseContent = await response.Content.ReadAsStringAsync();

        //        if (response.IsSuccessStatusCode)
        //        {
        //            dynamic jsonResponse = JsonConvert.DeserializeObject(responseContent);
        //            string shipmentId = jsonResponse.shipmentId;
        //            Console.WriteLine($"✅ Shipping Label Generated! Shipment ID: {shipmentId}");
        //            return shipmentId;
        //        }
        //        else
        //        {
        //            Console.WriteLine($"❌ Error Generating Shipping Label: {response.StatusCode}, {responseContent}");
        //            return null;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"❌ Error generating shipping label: {ex.Message}");
        //        return null;
        //    }
        //}


        //public static async Task<string> CreateShipmentAsync()
        //{
        //    string accessToken = await AmazonSPAPIAuthHelper.GetAccessTokenAsync();
        //    using var httpClient = new HttpClient();

        //    string requestUrl = $"{ApiBaseUrl}/shipping/v1/shipments";

        //    var shippingRequest = new
        //    {
        //        clientReferenceId = Guid.NewGuid().ToString("N").Substring(0, 12),
        //        shipTo = new
        //        {
        //            name = "John Doe",
        //            addressLine1 = "1 Infinite Loop",
        //            city = "Cupertino",
        //            postalCode = "95014",
        //            countryCode = "US"
        //        },
        //        shipFrom = new
        //        {
        //            name = "Amazon Warehouse",
        //            addressLine1 = "410 Terry Ave N",
        //            city = "Seattle",
        //            postalCode = "98109",
        //            countryCode = "US"
        //        },
        //        containers = new[]
        //        {
        //    new
        //    {
        //        containerType = "PACKAGE",
        //        containerReferenceId = "ContainerRefId-01",
        //        items = new[]
        //        {
        //            new
        //            {
        //                title = "Sample Product",
        //                quantity = 1,
        //                unitPrice = new { unit = "USD", value = 10.00 },
        //                unitWeight = new { unit = "lb", value = 1.0 }
        //            }
        //        },
        //        dimensions = new
        //        {
        //            length = 10,
        //            width = 5,
        //            height = 3,
        //            unit = "IN"
        //        },
        //        weight = new
        //        {
        //            unit = "lb",
        //            value = 1.0
        //        },
        //        value = new
        //        {
        //            unit = "USD",
        //            value = 10.00
        //        }
        //    }
        //},
        //        serviceType = "Amazon Shipping Ground",
        //        labelSpecifications = new
        //        {
        //            format = "PDF",
        //            labelStockSize = "4x6"
        //        }
        //    };

        //    var requestJson = JsonConvert.SerializeObject(shippingRequest, Formatting.Indented);
        //    var request = new HttpRequestMessage(HttpMethod.Post, requestUrl)
        //    {
        //        Content = new StringContent(requestJson, Encoding.UTF8, "application/json")
        //    };
        //    request.Headers.Add("x-amz-access-token", accessToken);

        //    try
        //    {
        //        var response = await httpClient.SendAsync(request);
        //        var responseContent = await response.Content.ReadAsStringAsync();

        //        if (response.IsSuccessStatusCode)
        //        {
        //            dynamic jsonResponse = JsonConvert.DeserializeObject(responseContent);
        //            string shipmentId = jsonResponse.shipmentId;
        //            Console.WriteLine($"✅ Shipment Created! Shipment ID: {shipmentId}");
        //            return shipmentId;
        //        }
        //        else
        //        {
        //            Console.WriteLine($"❌ Error Creating Shipment: {response.StatusCode}, {responseContent}");
        //            return null;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"❌ Error creating shipment: {ex.Message}");
        //        return null;
        //    }
        //}


        //public static async Task DownloadShippingLabelAsync(string shipmentId)
        //{
        //    string accessToken = await AmazonSPAPIAuthHelper.GetAccessTokenAsync();
        //    using var httpClient = new HttpClient();

        //    string requestUrl = $"{ApiBaseUrl}/shipping/v1/shipments/{shipmentId}/documents?format=PDF";

        //    var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
        //    request.Headers.Add("x-amz-access-token", accessToken);

        //    try
        //    {
        //        var response = await httpClient.SendAsync(request);
        //        var responseContent = await response.Content.ReadAsByteArrayAsync();

        //        if (response.IsSuccessStatusCode)
        //        {
        //            string filePath = $"shipping_label_{shipmentId}.pdf";
        //            System.IO.File.WriteAllBytes(filePath, responseContent);
        //            Console.WriteLine($"Shipping label downloaded: {filePath}");
        //        }
        //        else
        //        {
        //            Console.WriteLine($"❌ Error Downloading Shipping Label: {response.StatusCode}, {System.Text.Encoding.UTF8.GetString(responseContent)}");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"❌ Error downloading shipping label: {ex.Message}");
        //    }
        //}

        #region SaveToDB


        #endregion

    }

    // Etsy
    public class EtsyService
    {

    }
}
