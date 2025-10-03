using System.Collections.Generic;
using System;


namespace BackendServiceHub.DTOs.Order.Requests
{
    public class OrderCreateRequest
    {
        public int CustomerId { get; set; }
        public List<OrderItemRequest> OrderItems { get; set; }
        public decimal TotalAmount { get; set; }
    }
    public class OrderItemRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    
}