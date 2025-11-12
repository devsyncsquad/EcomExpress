using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkerServiceAWS.Model
{
    public class OrderItems
    {
        [Key]
        public int ItemId { get; set; }

        public string? AmazonOrderId { get; set; }

        public string? OrderItemId { get; set; }

        public string? ASIN { get; set; }

        public string? SellerSKU { get; set; }

        public string? Title { get; set; }

        public int? QuantityOrdered { get; set; }

        [MaxLength(10)]
        public string? TexCurrencyCode { get; set; }

        public decimal? TexAmount { get; set; }

        [MaxLength(10)]
        public string? PriceCurrencyCode { get; set; }

        public decimal? PriceAmount { get; set; }

        [MaxLength(50)]
        public string? Model { get; set; }

        [MaxLength(50)]
        public string? ResponsibleParty { get; set; }

        public int? NumberOfItems { get; set; }

        public bool? IsBuyerRequestedCancel { get; set; }

        [MaxLength(500)]
        public string? BuyerCancelReason { get; set; }

        public bool? IsGift { get; set; }

        [MaxLength(50)]
        public string? ConditionId { get; set; }

        [MaxLength(50)]
        public string? ConditionSubtypeId { get; set; }

        public bool? IsTransparency { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [MaxLength(50)]
        public string? AssignTo { get; set; }

        [MaxLength(50)]
        public string? OrderItemStatus { get; set; }

        public DateTime? LastUpdatedAt { get; set; }
    }
}
