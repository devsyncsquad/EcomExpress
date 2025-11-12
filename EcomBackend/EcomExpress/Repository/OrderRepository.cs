using EcomExpress.Data;
using EcomExpress.Interface;
using EcomExpress.Model;
using EcomExpress.Model.Order;
using EcomExpress.Model.Products;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EcomExpress.Repository
{
    public class OrderRepository : IOrder
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<OrderRepository> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public OrderRepository(ApplicationDbContext context, ILogger<OrderRepository> logger, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public ServiceResponse<List<Order>> GetOrdersByUserAsync(int userId, int? storeId, string status, DateTime? startDate, DateTime? endDate, int recordCount, int pageNo)
        {
            var startDateTime = startDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? "2000-01-01 00:00:00";
            var endDateTime = endDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            string storeIds;

            if (storeId == 0)
            {
                var userStoreIds = _context.UserStores
                    .Where(x => x.UserId == userId)
                    .Select(x => x.StoreId)
                    .ToList();
                storeIds = string.Join(",", userStoreIds);
            }
            else
            {
                storeIds = storeId.ToString();
            }

            string statusFilter = (status != "0" && !string.IsNullOrEmpty(status))
                ? $" AND OrderStatus = '{status}'"
                : "";

            string baseWhereClause = $@"
                StoreId IN ({storeIds}) 
                AND PurchaseDate BETWEEN '{startDateTime}' AND '{endDateTime}' 
                {statusFilter}";

            string query = $@"
                SELECT * FROM Orders 
                WHERE {baseWhereClause}
                ORDER BY PurchaseDate DESC 
                OFFSET {(pageNo - 1) * recordCount} ROWS 
                FETCH NEXT {recordCount} ROWS ONLY;
            ";

            var orders = _context.Orders.FromSqlRaw(query).ToList();

            int totalOrders = _context.Orders.FromSqlRaw($"SELECT * FROM Orders WHERE {baseWhereClause}").Count();

            return new ServiceResponse<List<Order>>
            {
                Message = "Orders retrieved successfully",
                Result = orders,
                Success = true,
                TotalRecords = totalOrders,
                PageNumber = pageNo,
                PageSize = recordCount
            };
        }

        public ServiceResponse<List<VOrderItem>> GetOrdersItemsByUserAsync(int userId, int? storeId, string status, DateTime? startDate, DateTime? endDate, int recordCount, int pageNo)
        {
            var startDateTime = startDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? "2000-01-01 00:00:00";
            var endDateTime = endDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            string userClause = " and AssignTo="+userId;

            var userRole=_context.UserRole.FirstOrDefault(x=>x.UserId==userId);
            if (userRole != null)
            {
                if (userRole.RoleId == 1)
                {
                    userClause = "";
                }
            }

            string storeIds;

            if (storeId == 0)
            {
                var userStoreIds = _context.UserStores
                    .Where(x => x.UserId == userId)
                    .Select(x => x.StoreId)
                    .ToList();
                storeIds = string.Join(",", userStoreIds);
            }
            else
            {
                storeIds = storeId.ToString();
            }

            string statusFilter = (status != "0" && !string.IsNullOrEmpty(status))
                ? $" AND OrderStatus = '{status}'"
                : "";

            string baseWhereClause = $@"
                StoreId IN ({storeIds}) 
                AND PurchaseDate BETWEEN '{startDateTime}' AND '{endDateTime}' {userClause}
                {statusFilter}";

            string query = $@"
                SELECT * FROM VOrderItems 
                WHERE {baseWhereClause} 
                ORDER BY PurchaseDate DESC 
                OFFSET {(pageNo - 1) * recordCount} ROWS 
                FETCH NEXT {recordCount} ROWS ONLY;
            ";

            var ordersItems = _context.VOrderItems.FromSqlRaw(query).ToList();

            foreach (var item in ordersItems)
            {
                if (!string.IsNullOrEmpty(item.Images))
                {
                    try
                    {
                        var imageArray = JArray.Parse(item.Images);
                        if (imageArray != null && imageArray.Count > 0)
                        {
                            var firstImageLink = imageArray[0]?["link"]?.ToString();
                            var secondImageLink = imageArray.Count > 1 ? imageArray[1]?["link"]?.ToString() : null;
                            item.Images = secondImageLink ?? firstImageLink;
                        }
                    }
                    catch (Exception)
                    {
                        item.Images = null;
                    }
                }
            }

            int totalOrders = _context.VOrderItems.FromSqlRaw($"SELECT * FROM VOrderItems WHERE {baseWhereClause}").Count();

            return new ServiceResponse<List<VOrderItem>>
            {
                Message = "Orders Items retrieved successfully",
                Result = ordersItems,
                Success = true,
                TotalRecords = totalOrders,
                PageNumber = pageNo,
                PageSize = recordCount
            };
        }

        public ServiceResponse<IEnumerable<VOrders>> GetOrders()
        {
            try
            {
                var baseUrl = "http://localhost:7201";
                var orders = _context.VOrders.ToList();
                foreach (var order in orders)
                {
                    if (!string.IsNullOrEmpty(order.IsCustomize))
                    {
                        order.IsCustomize = $"{baseUrl}{order.IsCustomize}";
                    }
                }
                if (!orders.Any())
                {
                    _logger.LogWarning("No orders found.");
                }

                var totalOrderInfo = orders.FirstOrDefault();

                return new ServiceResponse<IEnumerable<VOrders>>()
                {
                    Message = "",
                    Result = orders,
                    Success = true,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Database Error in GetOrders: {ex.Message}");
                return new ServiceResponse<IEnumerable<VOrders>>()
                {
                    Message = ex.Message,
                    Success = false,
                    Result = null
                };
            }
        }

        public ServiceResponse<IEnumerable<VOrderItem>> GetOrdersItems(string amazonorderid)
        {
            try
            {
                var orders = _context.VOrderItems
                    .Where(o => o.AmazonOrderId == amazonorderid)
                    .ToList();

                if (!orders.Any())
                {
                    _logger.LogWarning($"No order items found for AmazonOrderId: {amazonorderid}");
                }

                return new ServiceResponse<IEnumerable<VOrderItem>>()
                {
                    Message = "Order items fetched successfully.",
                    Result = orders,
                    Success = true,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Database Error in GetOrdersItems: {ex.Message}");
                return new ServiceResponse<IEnumerable<VOrderItem>>()
                {
                    Message = ex.Message,
                    Success = false,
                    Result = null
                };
            }
        }

        public async Task<ServiceResponse<Order?>> EditOrderAsync(EditOrderDto dto)
        {
            var response = new ServiceResponse<Order?>();

            try
            {
                var order = await _context.Orders.FindAsync(dto.OrderId);

                if (order == null)
                {
                    response.Success = false;
                    response.Message = $"Order with ID {dto.OrderId} not found.";
                    return response;
                }

                if (dto.IsCustomize != null && dto.IsCustomize.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                    Directory.CreateDirectory(uploadsFolder);

                    var uniqueFileName = $"{Guid.NewGuid()}_{dto.IsCustomize.FileName}";
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await dto.IsCustomize.CopyToAsync(stream);
                    }

                    order.IsCustomize = "/uploads/" + uniqueFileName;
                }

                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Order customized successfully.";
                response.Result = order;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in EditOrder: {ex.Message}");
                return new ServiceResponse<Order?>
                {
                    Success = false,
                    Message = "An error occurred while customizing the order.",
                    Result = null
                };
            }
        }

        public async Task<ServiceResponse<Order?>> GetOrderByIdAsync(int OrderId)
        {
            var response = new ServiceResponse<Order?>();

            try
            {
                var order = await _context.Orders.FindAsync(OrderId);

                if (order == null)
                {
                    response.Success = false;
                    response.Message = $"Order with ID {OrderId} not found.";
                    return response;
                }

                if (!string.IsNullOrEmpty(order.IsCustomize))
                {
                    var request = _httpContextAccessor.HttpContext?.Request;
                    var baseUrl = $"{request?.Scheme}://{request?.Host}";
                    order.IsCustomize = $"{baseUrl}{order.IsCustomize}";
                }
                response.Success = true;
                response.Message = "Order fetched successfully.";
                response.Result = order;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in GetOrderByIdAsync: {ex.Message}");

                return new ServiceResponse<Order?>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the order.",
                    Result = null
                };
            }
        }

        public async Task<ServiceResponse<List<Order>>> GetOrdersByStatusAsync(string status)
        {
            var response = new ServiceResponse<List<Order>>();

            try
            {
                var orders = await _context.Orders
                    .Where(o => o.OrderStatus != null && o.OrderStatus.ToLower() == status.ToLower())
                    .ToListAsync();

                if (orders == null || orders.Count == 0)
                {
                    response.Success = false;
                    response.Message = $"No orders found with status '{status}'.";
                    return response;
                }

                response.Success = true;
                response.Result = orders;
                response.Message = $"Found {orders.Count} order(s) with status '{status}'.";
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in GetOrdersByStatusAsync: {ex.Message}");
                return new ServiceResponse<List<Order>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving orders.",
                    Result = null
                };
            }
        }

        public IEnumerable<ProductCatalogItems> GetCatalogItems()
        {
            try
            {
                var catalogItems = _context.CatalogItems.ToList();
                if (!catalogItems.Any())
                {
                    _logger.LogWarning("No catalog items found.");
                }
                return catalogItems;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Database Error in GetCatalogItems: {ex.Message}");
                return new List<ProductCatalogItems>();
            }
        }

        public IEnumerable<V_ProductOrderDetails> GetProductOrderDetails()
        {
            try
            {
                var orders = _context.V_Product_Orders_Details.ToList();
                if (!orders.Any())
                {
                    _logger.LogWarning("No product order details found.");
                    return orders;
                }

                foreach (var order in orders)
                {
                    if (!string.IsNullOrEmpty(order.Images?.ToString()))
                    {
                        try
                        {
                            order.Images = JsonConvert.DeserializeObject<List<ProductImage>>(order.Images.ToString());
                        }
                        catch (JsonException jsonEx)
                        {
                            _logger.LogError($"JSON Deserialization Error for Order {order.AmazonOrderId}: {jsonEx.Message}");
                        }
                    }
                }

                return orders;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Database Error in GetProductOrderDetails: {ex.Message}");
                return new List<V_ProductOrderDetails>();
            }
        }

        public ServiceResponse<bool> AssignOrderItems( AssignOrder assignOrder)
        {
            int isSuccess = 0;
            for (int i = 0; i < assignOrder.OrderItemIds.Count; i++)
            {
                var data = _context.OrderItems
                    .Where(x => x.OrderItemId == assignOrder.OrderItemIds[i])
                    .FirstOrDefault();

                if (data != null)
                {
                    data.AssignTo = assignOrder.UserId;
                    data.OrderItemStatus = assignOrder.OrderItemStatus;
                    data.LastUpdatedAt= DateTime.Now;

                    isSuccess = isSuccess+ _context.SaveChanges();
                    
                }

            }
            return new ServiceResponse<bool>
            {   
                Result=isSuccess >0,
                Success = isSuccess > 0,
                Message = isSuccess > 0 ? "Order items assigned successfully." : "Failed to assign order items."
                };
        }

    }
}