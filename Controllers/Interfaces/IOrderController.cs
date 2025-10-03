using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using BackendServiceHub.DTOs.Order.Requests;
using BackendServiceHub.Models;
using System;


namespace BackendServiceHub.Controllers.Interfaces
{
    public interface IOrderController: IBaseController<Order>
    {
        Task<IActionResult> GetOrderDetailsAsync(int orderId);

        Task<IActionResult> AddOrderAsync(OrderCreateRequest newOrder);

        Task<IActionResult> UpdateOrderAsync(int orderId, OrderUpdateRequest updatedOrder);
    }
}