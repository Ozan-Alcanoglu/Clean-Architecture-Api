using BackendServiceHub.Models;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace BackendServiceHub.Data.Repositories.Interfaces
{
    public interface IOrderRepository : IBaseRepository<Order>
    {
        Task<IEnumerable<Order>> GetOrdersByUserIdAsync(int userId);
    }
}