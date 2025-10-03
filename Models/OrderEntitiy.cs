using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BackendServiceHub.Models
{
    public class Order : BaseEntity<Order>
    {
        [Required]
        public int UserId { get; set; }
        
        [Required]
        public decimal TotalAmount { get; set; }

        public Order() { }

        public Order(int userId, decimal totalAmount)
        {
            UserId = userId;
            TotalAmount = totalAmount;
        }
    }
}