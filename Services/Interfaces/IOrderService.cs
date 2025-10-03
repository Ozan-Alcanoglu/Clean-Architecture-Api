using BackendServiceHub.Models;
using BackendServiceHub.Services.Interfaces;
using BackendServiceHub.DTOs.Order.Requests;
using BackendServiceHub.DTOs.Order.Responses;
using System.Threading.Tasks;

namespace BackendServiceHub.Services.Interfaces
{
    public interface IOrderService : IBaseService<Order> 
    {

        Task<OrderResponse> AddOrderAsync(OrderCreateRequest newOrder);

        Task<OrderResponse> UpdateOrderAsync(int orderId, OrderUpdateRequest updatedOrder);

    }
}