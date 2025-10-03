using System;  
using System.Collections.Generic;


namespace BackendServiceHub.DTOs.Order.Requests
{
    public class OrderUpdateRequest
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public decimal TotalAmount { get; set; }
    }
}