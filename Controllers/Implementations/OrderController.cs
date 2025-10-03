using BackendServiceHub.Controllers.Interfaces;
using BackendServiceHub.Services.Interfaces;
using BackendServiceHub.DTOs.Order.Requests;    
using BackendServiceHub.DTOs.Order.Responses;
using BackendServiceHub.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;


namespace BackendServiceHub.Controllers.Implementations
{
    public class OrderController : BaseController<Order>, IOrderController
    {

        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService) 
            : base(orderService) 
        {
            _orderService = orderService;
        }  

        [HttpGet("order-details")]
        public async Task<IActionResult> GetOrderDetailsAsync(int orderId)
        {
            throw new NotImplementedException();
        }

        [HttpPost("add-order")]
        public async Task<IActionResult> AddOrderAsync(OrderCreateRequest newOrder)
        {
            throw new NotImplementedException();
        }


        [HttpPut("update-order")]
        public async Task<IActionResult> UpdateOrderAsync(int orderId, OrderUpdateRequest updatedOrder)
        {
            throw new NotImplementedException();
        }
    }
}