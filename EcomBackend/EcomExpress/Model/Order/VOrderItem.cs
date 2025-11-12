namespace EcomExpress.Model.Order
{
    public class VOrderItem
    {
        public string AmazonOrderId { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public string? OrderStatus { get; set; }
        public string? OrderType { get; set; }
        public string? MarketplaceId { get; set; }
        public string? IsCustomize { get; set; }
        public string? OrderItemId { get; set; }
        public string? ASIN { get; set; }
        public string? Title { get; set; }
        public int? QuantityOrdered { get; set; }
        public int? QuantityShipped { get; set; }
        //public string? ConditionId { get; set; }
        public string? OrderItemStatus { get; set; }
        public string? AssignTo { get; set; }
        public string? AssignedToName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? NumberOfItemsShipped { get; set; }
        public int? NumberOfItemsUnshipped { get; set; }
        public int? StoreId { get; set; }
        public int? ClientId { get; set; }
        public int? ChannelId { get; set; }
        public string? ModelNumber { get; set; }
        //public string? Color { get; set; }
        //public string? Size { get; set; }
        //public string? Style { get; set; }
        //public DateTime? ReleaseDate { get; set; }
        public string? Images { get; set; }

        public string? BuyerName { get; set; }
        public int? OrderTotalAmount { get; set; }
        public string? ShippingState { get; set; }
        public string? ShippingCity { get; set; }
        public string? ShippingPostalCode { get; set; }
        public string? ShippingCountry { get; set; }
        public string? ClientName { get; set; }
        public string? OrderCurrency { get; set; }
        //public DateTime? EarliestDeliveryDate { get; set; }
        //public DateTime? EarliestShipDate { get; set; }
        //public DateTime? LatestShipDate { get; set; }
        //public DateTime? LatestDeliveryDate { get; set; }
    }
}
