using BackendServiceHub.Models;
using BackendServiceHub.Data.Repositories.Interfaces;
using BackendServiceHub.Services.Interfaces;
using System;
using System.Threading.Tasks;
using BackendServiceHub.DTOs.Order.Requests;
using BackendServiceHub.DTOs.Order.Responses;
using System.Collections.Generic;
using BackendServiceHub.Data.Repositories.Dao;



namespace BackendServiceHub.Services.Implementations
{
    public class OrderService : BaseService<Order>, IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        

        public OrderService(IOrderRepository orderRepository, IProductRepository productRepository, IBaseRepository<Order> baseRepository) 
            : base(baseRepository)
        {
            _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        }

    

        public async Task<OrderResponse> AddOrderAsync(OrderCreateRequest newOrder)
        {
            var order = new Order
            {
                UserId = newOrder.CustomerId,
                TotalAmount = newOrder.TotalAmount
            };

            return new OrderResponse
            {
                OrderId = order.Id,
                TotalAmount = newOrder.TotalAmount
            };
        }

        public async Task<OrderResponse> UpdateOrderAsync(int orderId, OrderUpdateRequest updatedOrder)
        {
            var existingOrder = await _orderRepository.GetByIdAsync(orderId);
            if (existingOrder == null)
            {
                throw new Exception("Order not found.");
            }

            existingOrder.TotalAmount = updatedOrder.TotalAmount;
            await _orderRepository.UpdateAsync(existingOrder);

            var response = new OrderResponse
            {
                OrderId = existingOrder.Id,
                TotalAmount = existingOrder.TotalAmount
            }; 

            return response;
        }
    }
}