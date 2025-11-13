using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcomExpress.Model.Products
{
    public class ProductCatalogItems
    {
        [Key]
        [Column("CatalogItemId")]
        public int CatalogItemId { get; set; }   // was Id

        // DB: catalogAsin
        [Required]
        [Column("catalogAsin")]
        public string ASIN { get; set; } = null!;

        // DB: Brand
        public string? Brand { get; set; }

        // DB: ItemName
        [Required]
        public string ItemName { get; set; } = null!;

        // DB: ModelNumber
        public string? ModelNumber { get; set; }

        // DB: Manufacturer
        public string? Manufacturer { get; set; }

        // DB: PartNumber
        public string? PartNumber { get; set; }

        // ❌ Not in table -> keep but not mapped
        [NotMapped] public string? Color { get; set; }
        [NotMapped] public string? Size { get; set; }

        // DB: Style
        public string? Style { get; set; }

        // DB: ProductSiteLaunchDate (mapped to ReleaseDate)
        [Column("ProductSiteLaunchDate")]
        public DateTime? ReleaseDate { get; set; }

        // DB: NumberOfItems (mapped to PackageQuantity)
        [Column("NumberOfItems")]
        public int? PackageQuantity { get; set; }

        // DB: ItemClassification
        public string? ItemClassification { get; set; }

        // DB: TradeInEligible (bit/int -> bool works if bit)
        public bool TradeInEligible { get; set; }

        // DB: WebsiteDisplayGroup / WebsiteDisplayGroupName
        public string? WebsiteDisplayGroup { get; set; }
        public string? WebsiteDisplayGroupName { get; set; }
        public bool AdultProduct { get; set; }
        public bool Autographed { get; set; }
        public bool Memorabilia { get; set; }

        // Images are not a DB column (you already had this right)
        [NotMapped]
        public List<ImageData> Images { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public string? MainImageLink { get; set; }         
        [Column("ModelName")] public string? ModelName { get; set; }
        public double? ListPrice { get; set; }
        [Column("WebsiteShippingWeight_Value")] public double? WebsiteShippingWeightValue { get; set; }
        [Column("WebsiteShippingWeight_Unit")]  public string?  WebsiteShippingWeightUnit  { get; set; }

        [Column("ItemThickness")]
        public double? ItemThickness { get; set; }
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
