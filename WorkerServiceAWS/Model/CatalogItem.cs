using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkerServiceAWS.Model
{
    public class CatalogItem
    {
        public int CatalogItemId { get; set; }
        public string? catalogAsin { get; set; }

        // Attributes
        public string? WebsiteShippingWeight_Unit { get; set; }
        public string? WebsiteShippingWeight_Value { get; set; }
        public string? VariationTheme_Name { get; set; }
        public string? IncludedComponents { get; set; }
        public bool? SkipOffer { get; set; }
        public string? Manufacturer { get; set; }
        public string? Ean { get; set; }
        public string? Upc { get; set; }
        public string? ModelName { get; set; }
        public double? MervRating { get; set; }
        public string? BulletPoint1 { get; set; }
        public string? BulletPoint2 { get; set; }
        public string? BulletPoint3 { get; set; }
        public string? BulletPoint4 { get; set; }
        public double? ItemDimension_Length { get; set; }
        public double? ItemDimension_Width { get; set; }
        public double? ItemDimension_Height { get; set; }
        public string? ModelNumber { get; set; }
        public string? ProductDescription { get; set; }
        public string? Brand { get; set; }
        public string? DGHzRegulation { get; set; }
        public string? UnspscCode { get; set; }
        public string? ItemName { get; set; }
        public double? ListPrice { get; set; }
        public string? ItemTypeKeyword { get; set; }
        public DateTime? ProductSiteLaunchDate { get; set; }
        public bool? IsOemAuthorized { get; set; }
        public int? NumberOfItems { get; set; }
        public string? CompatibleDevices { get; set; }
        public string? Material { get; set; }
        public string? ProductGrade { get; set; }
        public string? WarrantyDescription { get; set; }
        public string? PartNumber { get; set; }
        public string? Style { get; set; }
        public double? UnitCount { get; set; }
        public string? UnitCountType { get; set; }
        public double? ItemThickness { get; set; }

        // Images
        public string? MainImageLink { get; set; }

        // Summaries
        public bool? AdultProduct { get; set; }
        public bool? Autographed { get; set; }
        public bool? Memorabilia { get; set; }
        public string? BrowseClassification_DisplayName { get; set; }
        public string? BrowseClassification_Id { get; set; }
        public string? ItemClassification { get; set; }
        public string? ManufacturerSummary { get; set; }
        public bool? TradeInEligible { get; set; }
        public string? WebsiteDisplayGroup { get; set; }
        public string? WebsiteDisplayGroupName { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
