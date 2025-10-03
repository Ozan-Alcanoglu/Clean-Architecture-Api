using BackendServiceHub.Data.Database;
using BackendServiceHub.Data.Repositories.Dao;
using BackendServiceHub.Models;
using BackendServiceHub.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BackendServiceHub.Data.Repositories.Dao
{
    public class OrderRepository : BaseRepository<Order> , IOrderRepository{

        private readonly ApplicationDbContext _dbcontext;

        public OrderRepository(ApplicationDbContext context) : base(context)
        {
            _dbcontext = context;
        }

        public async Task<IEnumerable<Order>> GetOrdersByUserIdAsync(int userId){

            return await _dbcontext.Orders.Where(o => o.UserId == userId).ToListAsync();
        }
    }
}