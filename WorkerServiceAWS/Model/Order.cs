using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkerServiceAWS.Model
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        public string? AmazonOrderId { get; set; }
        public string? BuyerEmail { get; set; }
        public string? Name { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? EarliestDeliveryDate { get; set; }
        public DateTime? EarliestShipDate { get; set; }
        public DateTime? LatestShipDate { get; set; }
        public DateTime? LatestDeliveryDate { get; set; }
        public string? OrderStatus { get; set; }
        public string? SalesChannel { get; set; }
        public string? FulfillmentChannel { get; set; }
        public int? NumberOfItemsShipped { get; set; }
        public int? NumberOfItemsUnshipped { get; set; }
        public string? OrderType { get; set; }
        public bool? IsPremiumOrder { get; set; }
        public bool? IsPrime { get; set; }
        public bool? HasRegulatedItems { get; set; }
        public bool? IsReplacementOrder { get; set; }
        public bool? IsSoldByAB { get; set; }
        public bool? IsAccessPointOrder { get; set; }
        public bool? IsBusinessOrder { get; set; }
        public bool? IsGlobalExpressEnabled { get; set; }
        public string? MarketplaceId { get; set; }
        public string? PaymentMethod { get; set; }
        public string? ShipServiceLevel { get; set; }
        public string? ShipmentServiceLevelCategory { get; set; }
        public decimal? Amount { get; set; }
        public DateTime? LastUpdateDate { get; set; }   

        public string? StateOrRegion { get; set; }
        public string? City { get; set; }
        public string? PostalCode { get; set; }
        public string? CountryCode { get; set; }
        public string? AddressLine1 { get; set; }

        public bool HasAutomatedShippingSettings { get; set; }
        public string? Note { get; set; }
        public string? IsCustomize { get; set; }
        public int StoreId { get; set; }
    }
}
