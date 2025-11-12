using System.ComponentModel.DataAnnotations;

namespace EcomExpress.Model.Order
{
    public class OrderItems
    {
        [Key]
        public int ItemId { get; set; }
        public required string AmazonOrderId { get; set; }
        public required string OrderItemId { get; set; }
        public required string ASIN { get; set; }
        public string? SellerSKU { get; set; }
        public required string Title { get; set; }
        public int QuantityOrdered { get; set; }
        public int QuantityShipped { get; set; }
        public decimal? ItemPriceAmount { get; set; }
        public string? ItemPriceCurrency { get; set; }
        public decimal? ItemTaxAmount { get; set; }
        public string? ItemTaxCurrency { get; set; }
        public decimal? PromotionDiscountAmount { get; set; }
        public string? PromotionDiscountCurrency { get; set; }
        public decimal? PromotionDiscountTaxAmount { get; set; }
        public string? PromotionDiscountTaxCurrency { get; set; }
        public string? TaxCollectionModel { get; set; }
        public string? TaxCollectionResponsibleParty { get; set; }
        public int? ProductInfoNumberOfItems { get; set; }
        public bool? BuyerRequestedCancel { get; set; }
        public string? BuyerCancelReason { get; set; }
        public bool IsGift { get; set; }
        public string? ConditionId { get; set; }
        public string? ConditionSubtypeId { get; set; }
        public string? OrderItemStatus { get; set; }
        public int? AssignTo { get; set; }
        public bool IsTransparency { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastUpdatedAt { get; set; }
    }
}
