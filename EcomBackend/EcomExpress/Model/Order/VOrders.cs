namespace EcomExpress.Model.Order
{
    public class VOrders
    {
        public int OrderId { get; set; }
        public required string AmazonOrderId { get; set; }
        public string? BuyerEmail { get; set; }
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
        public bool? IsISPU { get; set; }
        public bool? IsAccessPointOrder { get; set; }
        public bool? IsBusinessOrder { get; set; }
        public bool? IsGlobalExpressEnabled { get; set; }
        public string? MarketplaceId { get; set; }
        public string? PaymentMethod { get; set; }
        public string? ShipServiceLevel { get; set; }
        public string? ShipmentServiceLevelCategory { get; set; }
        public decimal? OrderTotalAmount { get; set; }
        public string? OrderTotalCurrency { get; set; }
        public DateTime? LastUpdateDate { get; set; }
        public string? ShippingState { get; set; }
        public string? ShippingCity { get; set; }
        public string? ShippingPostalCode { get; set; }
        public string? ShippingCountry { get; set; }
        public string? DefaultShipFromState { get; set; }
        public string? DefaultShipFromCity { get; set; }
        public string? DefaultShipFromPostalCode { get; set; }
        public string? DefaultShipFromCountry { get; set; }
        public bool? HasAutomatedShippingSettings { get; set; }
        public string? IsCustomize { get; set; }

        // Summary counts (nullable to handle possible nulls from the database)
        public int? TotalOrders { get; set; }
        public int? TotalShipped { get; set; }
        public int? TotalUnshipped { get; set; }
        public int? TotalPending { get; set; }
        public int? TotalCancelled { get; set; }
    }
}
