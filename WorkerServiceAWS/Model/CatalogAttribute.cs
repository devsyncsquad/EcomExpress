using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkerServiceAWS.Model
{
    public class CatalogAttribute
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string ASIN { get; set; }

        [Required]
        [MaxLength(255)]
        public string AttributeKey { get; set; }

        public string AttributeValue { get; set; }

        [MaxLength(50)]
        public string Unit { get; set; }  // New column for measurement units

        [MaxLength(10)]
        public string LanguageTag { get; set; } // New column for language

        [MaxLength(10)]
        public string Currency { get; set; }  // New column for currency

        [MaxLength(100)]
        public string Type { get; set; }  // New column for identifiers like UPC, EAN

        [MaxLength(50)]
        public string MarketplaceId { get; set; }

        [ForeignKey("ASIN")]
        public CatalogItem CatalogItem { get; set; }

        public int CatalogItemId { get; set; }
    }
}
