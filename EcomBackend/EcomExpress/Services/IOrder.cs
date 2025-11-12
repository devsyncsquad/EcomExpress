using EcomExpress.Model;
using EcomExpress.Model.Order;
using EcomExpress.Model.Products;

namespace EcomExpress.Interface
{
    public interface IOrder
    {
        public ServiceResponse<List<Order>> GetOrdersByUserAsync(int userId, int? storeId, string status, DateTime? startDate, DateTime? endDate, int recordCount, int pageNo);

        public ServiceResponse<List<VOrderItem>> GetOrdersItemsByUserAsync(int userId, int? storeId, string status, DateTime? startDate, DateTime? endDate, int recordCount, int pageNo);

        public ServiceResponse<IEnumerable<VOrders>> GetOrders();

        public ServiceResponse<IEnumerable<VOrderItem>> GetOrdersItems(string amazonorderid);

        public Task<ServiceResponse<Order?>> EditOrderAsync(EditOrderDto dto);

        public Task<ServiceResponse<Order?>> GetOrderByIdAsync(int OrderId);

        public Task<ServiceResponse<List<Order>>> GetOrdersByStatusAsync(string status);

        //public IEnumerable<OrdersItems> GetOrdersItems();

        public IEnumerable<ProductCatalogItems> GetCatalogItems();

        public IEnumerable<V_ProductOrderDetails> GetProductOrderDetails();

        public ServiceResponse<bool> AssignOrderItems(AssignOrder assignOrder);

        //OrdersSummary GetOrdersSummary();
    }
}
