using BackendServiceHub.Data.Database;
using BackendServiceHub.Data.Repositories.Interfaces;
using BackendServiceHub.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BackendServiceHub.Data.Repositories.Dao
{
    public class ProductRepository: BaseRepository<Product>, IProductRepository
    {
        private readonly ApplicationDbContext _dbcontext;

        public ProductRepository(ApplicationDbContext context) : base(context)
        {
            _dbcontext = context;
        }


        
    }
}