using EcomExpress.Interface;
using EcomExpress.Model.Stores;
using EcomExpress.Model;
using Microsoft.AspNetCore.Mvc;
using System;
using EcomExpress.Model.Order;
using Microsoft.EntityFrameworkCore;

namespace EcomExpress.Controllers
{
    [Route("api/orders")]
    [ApiController]
    public class OrdersManagementController : ControllerBase
    {
        private readonly IOrder _orderServices;

        public OrdersManagementController(IOrder orderServices)
        {
            _orderServices = orderServices;
        }

        [HttpGet("GetOrderslist")]
        public ActionResult<ServiceResponse<List<VOrders>>> GetOrders()
        {
            var response = new ServiceResponse<List<VOrders>>();

            try
            {
                var orders = _orderServices.GetOrders();

                if (orders == null || orders.Result == null || !orders.Result.Any())
                {
                    response.Message = "No orders found.";
                    response.Success = false;
                    response.Result = null;
                    return NotFound(response);
                }

                response.Message = "Orders fetched successfully.";
                response.Success = true;
                response.Result = orders.Result.ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "An error occurred while fetching orders.";
                response.Success = false;
                response.Result = null;
                return StatusCode(500, response);
            }
        }

        [HttpGet("GetOrdersItemslist")]
        public ActionResult<ServiceResponse<List<VOrderItem>>> GetOrdersItems([FromQuery] string amazonorderid)
        {
            var response = new ServiceResponse<List<VOrderItem>>();

            try
            {
                var orders = _orderServices.GetOrdersItems(amazonorderid);

                if (orders == null || orders.Result == null || !orders.Result.Any())
                {
                    response.Message = "No orders item found.";
                    response.Success = false;
                    response.Result = null;
                    return NotFound(response);
                }

                response.Message = "Order items fetched successfully.";
                response.Success = true;
                response.Result = orders.Result.ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "An error occurred while fetching order items.";
                response.Success = false;
                response.Result = null;
                return StatusCode(500, response);
            }
        }

        [HttpPut("orders/CustomizeOrder")]
        public async Task<IActionResult> EditOrder([FromForm] EditOrderDto dto)
        {
            var response = await _orderServices.EditOrderAsync(dto);

            if (!response.Success)
            {
                return NotFound(new { Message = response.Message });
            }

            return Ok(new { Message = response.Message });
        }

        [HttpGet("orders/GetOrderById/{id}")]
        public async Task<IActionResult> GetOrderById(int OrderId)
        {
            var response = await _orderServices.GetOrderByIdAsync(OrderId);

            if (!response.Success)
            {
                return NotFound(new { Message = response.Message });
            }

            return Ok(response);
        }

        // View Orders By Status 
        [HttpGet("by-status")]
        public async Task<IActionResult> GetOrdersByStatus([FromQuery] string orderStatus)
        {
            var response = await _orderServices.GetOrdersByStatusAsync(orderStatus);

            if (!response.Success)
                return NotFound(new { Message = response.Message });

            return Ok(response);
        }

        [HttpGet("catalog")]
        public IActionResult GetCatalogItems()
        {
            try
            {
                var items = _orderServices.GetCatalogItems();
                if (items == null || !items.Any())
                {
                    return NotFound(new { Message = "No catalog items found." });
                }

                return Ok(items);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "An error occurred while fetching catalog items.", Details = ex.Message });
            }
        }

        [HttpGet("product-details")]
        public IActionResult GetProductOrderDetails()
        {
            try
            {
                var productOrders = _orderServices.GetProductOrderDetails();
                if (productOrders == null || !productOrders.Any())
                {
                    return NotFound(new { Message = "No product order details found." });
                }

                return Ok(productOrders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "An error occurred while fetching product order details.", Details = ex.Message });
            }
        }

        [HttpGet("GetOrdersByUserAsync")]
        public ActionResult<ServiceResponse<List<Order>>> GetOrdersByUserAsync(
        int userId,
        int? storeId,
        string? status,
        DateTime? startDate,
        DateTime? endDate,
        int recordCount = 10,
        int pageNo = 1)
        {
            var result = _orderServices.GetOrdersByUserAsync(userId, storeId, status, startDate, endDate, recordCount, pageNo);
            return Ok(result);
        }

        [HttpGet("GetOrdersItemsByUserAsync")]
        public ActionResult<ServiceResponse<List<VOrderItem>>> GetOrdersItemsByUserAsync(
        int userId,
        int? storeId,
        string? status,
        DateTime? startDate,
        DateTime? endDate,
        int recordCount = 10,
        int pageNo = 1)
        {
            var result = _orderServices.GetOrdersItemsByUserAsync(userId, storeId, status, startDate, endDate, recordCount, pageNo);
            return Ok(result);
        }

        [HttpPost("AssignOrderItems")]
        public ServiceResponse<bool> AssignOrderItems(AssignOrder assignOrder)
        {
            var response = new ServiceResponse<bool>();

            try
            {
                if (assignOrder == null || assignOrder.OrderItemIds == null || !assignOrder.OrderItemIds.Any())
                {
                    
                    return new ServiceResponse<bool>
                    {
                        Message = "Invalid payload",
                        Success = false,
                        Result = false
                    };
                }

                var result = _orderServices.AssignOrderItems(assignOrder);

                if (!result.Success)
                {
                    
                    return  new ServiceResponse<bool>
                    {
                        Message = result.Message,
                        Success = false,
                        Result = false
                    };
                }

                return new ServiceResponse<bool>
                {
                    Message = result.Message,
                    Success = result.Success,
                    Result = result.Result
                };
            }
            catch (Exception ex)
            {
                return new ServiceResponse<bool>
                {
                    Message = $"An error occurred while assigning order items: {ex.Message}",
                    Success = false,
                    Result = false
                };
            }
        }

        //public async Task<IActionResult> AssignOrderItems([FromBody] AssignOrder assignOrder)
        //{
        //    if (assignOrder == null || assignOrder.OrderItemIds == null || !assignOrder.OrderItemIds.Any())
        //        return BadRequest("Invalid payload");

        //    var orderItems = _context.OrdersItems
        //        .Where(item => assignOrder.OrderItemIds.Contains(item.OrderItemId))
        //        .ToList();

        //    foreach (var item in orderItems)
        //    {
        //        item.AssignTo = assignOrder.UserId.ToString();
        //        item.OrderItemStatus = assignOrder.OrderItemStatus; // if you want to update this as well
        //    }

        //    await _context.SaveChangesAsync();

        //    return Ok(new { success = true, message = "Order items assigned successfully." });
        //}

    }
}