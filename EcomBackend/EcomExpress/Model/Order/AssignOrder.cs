using System.ComponentModel.DataAnnotations;

namespace EcomExpress.Model.Order
{
    public class AssignOrder
    {
        [Key]
        public int? UserId { get; set; }
        public string? OrderItemStatus { get; set; }
        public List<string> OrderItemIds { get; set; }
    }
}
