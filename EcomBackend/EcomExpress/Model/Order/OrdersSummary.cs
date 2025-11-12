using System.ComponentModel.DataAnnotations;

namespace EcomExpress.Model.Order
{
    public class OrdersSummary
    {
        public List<Order> Orders { get; set; }
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int ShippedOrders { get; set; }
        public int UnshippedOrders { get; set; }
        public int CancelledOrders { get; set; }
    }
}
