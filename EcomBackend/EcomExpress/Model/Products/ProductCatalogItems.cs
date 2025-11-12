using System.ComponentModel.DataAnnotations.Schema;

namespace EcomExpress.Model.Products
{
    public class ProductCatalogItems
    {
        public int Id { get; set; }
        public required string ASIN { get; set; }
        public string? Brand { get; set; }
        public required string ItemName { get; set; }
        public string? ModelNumber { get; set; }
        public string? Manufacturer { get; set; }
        public string? PartNumber { get; set; }
        public string? Color { get; set; }
        public string? Size { get; set; }
        public string? Style { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public int? PackageQuantity { get; set; }
        public string? ItemClassification { get; set; }
        public bool TradeInEligible { get; set; }
        public string? WebsiteDisplayGroup { get; set; }
        public string? WebsiteDisplayGroupName { get; set; }
        public string? MarketplaceId { get; set; }
        public bool AdultProduct { get; set; }
        public bool Autographed { get; set; }
        public bool Memorabilia { get; set; }
        [NotMapped]
        public List<ImageData> Images { get; set; } = new List<ImageData>();
        public DateTime CreatedAt { get; set; }
    }

    public class ImageData
    {
        public int Id { get; set; }
        public string? Variant { get; set; }
        public string? Link { get; set; }
        public int Height { get; set; }
        public int Width { get; set; }
    }
}
