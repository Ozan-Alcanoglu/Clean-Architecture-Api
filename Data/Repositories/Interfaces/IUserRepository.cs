using BackendServiceHub.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BackendServiceHub.Data.Repositories.Interfaces
{
    public interface IUserRepository : IBaseRepository<User>
    {
        Task<User> GetUserByEmailAsync(string email);
        Task<User> GetByUsernameAsync(string username);
        Task UpdateAsync(int id, User user);
        Task<User> AddUserAsync(User user);
    }
}