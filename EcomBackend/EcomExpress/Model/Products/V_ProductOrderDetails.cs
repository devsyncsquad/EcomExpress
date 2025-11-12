using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcomExpress.Model.Products
{
    public class V_ProductOrderDetails
    {
        public required string AmazonOrderId { get; set; }
        public DateTime PurchaseDate { get; set; }
        public required string OrderStatus { get; set; }
        public string? Title { get; set; }
        public required string ASIN { get; set; }
        public int QuantityOrdered { get; set; }
        public int QuantityShipped { get; set; }
        public decimal? ItemPriceAmount { get; set; }
        public decimal? ItemTaxAmount { get; set; }
        public string? ItemName { get; set; }
        public string? ModelNumber { get; set; }
        public string? PartNumber { get; set; }
        public string? Style { get; set; }
        public int? PackageQuantity { get; set; }
        [NotMapped]
        public List<ProductImage>? Images { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LatestShipDate { get; set; }
    }

    public class ProductImage
    {
        public int Id { get; set; }
        public string? Variant { get; set; }
        public string? Link { get; set; }
        public int Height { get; set; }
        public int Width { get; set; }
    }
}
