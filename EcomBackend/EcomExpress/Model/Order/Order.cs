using System.ComponentModel.DataAnnotations.Schema;

namespace EcomExpress.Model.Order
{
    public class Order
    {
        // === Columns that exist in the DB table ===
        public int OrderId { get; set; }
        public required string AmazonOrderId { get; set; }
        public string? BuyerEmail { get; set; }
        public string? Name { get; set; }                       // <— added (exists in DB)

        public DateTime PurchaseDate { get; set; }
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

        public bool IsPremiumOrder { get; set; }
        public bool IsPrime { get; set; }
        public bool HasRegulatedItems { get; set; }
        public bool IsReplacementOrder { get; set; }
        public bool IsSoldByAB { get; set; }
        public bool IsAccessPointOrder { get; set; }
        public bool IsBusinessOrder { get; set; }
        public bool IsGlobalExpressEnabled { get; set; }

        public string? MarketplaceId { get; set; }
        public string? PaymentMethod { get; set; }
        public string? ShipServiceLevel { get; set; }
        public string? ShipmentServiceLevelCategory { get; set; }

        // DB column is "Amount" (rename from OrderTotalAmount)
        public decimal? Amount { get; set; }                    // <— renamed to match DB

        public DateTime? LastUpdateDate { get; set; }

        // Use DB names instead of Shipping* (rename)
        public string? StateOrRegion { get; set; }              // <— was ShippingState
        public string? City { get; set; }                       // <— was ShippingCity
        public string? PostalCode { get; set; }                 // <— was ShippingPostalCode
        public string? CountryCode { get; set; }                // <— was ShippingCountry

        public string? AddressLine1 { get; set; }               // <— added (exists in DB)
        public bool HasAutomatedShippingSettings { get; set; }
        public string? Note { get; set; }                       // <— added (exists in DB)
        public string? IsCustomize { get; set; }                // file path in your sample
        public int? StoreId { get; set; }

        // === App-only fields (NOT in DB) ===
        [NotMapped] public bool IsISPU { get; set; }            // not in DB
        [NotMapped] public string? DefaultShipFromState { get; set; }
        [NotMapped] public string? DefaultShipFromCity { get; set; }
        [NotMapped] public string? DefaultShipFromPostalCode { get; set; }
        [NotMapped] public string? DefaultShipFromCountry { get; set; }
        [NotMapped] public string? OrderTotalCurrency { get; set; } // not in DB
        [NotMapped] public int? ClientId { get; set; }          // not in DB
        [NotMapped] public int? ChannelId { get; set; }         // not in DB
    }
}