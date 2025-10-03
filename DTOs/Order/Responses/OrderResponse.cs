using System;


namespace BackendServiceHub.DTOs.Order.Responses
{
    public class OrderResponse
    {
        public int OrderId { get; set; }
        public decimal TotalAmount { get; set; }
    }
}