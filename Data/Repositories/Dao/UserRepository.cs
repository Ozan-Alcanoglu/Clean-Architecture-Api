using BackendServiceHub.Data.Database;
using BackendServiceHub.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using BackendServiceHub.Models;

namespace BackendServiceHub.Data.Repositories.Dao
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        private readonly ApplicationDbContext _dbcontext;

        public UserRepository(ApplicationDbContext context) : base(context)
        {
            _dbcontext = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbcontext.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            return await _dbcontext.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User> GetByUsernameAsync(string username)
        {
            return await _dbcontext.Users.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task UpdateAsync(int id, User user)
        {
            var existingUser = await GetByIdAsync(id);
            if (existingUser != null)
            {
                _dbcontext.Entry(existingUser).CurrentValues.SetValues(user);
                await _dbcontext.SaveChangesAsync();
            }
        }

        public async Task<User> AddUserAsync(User user)
        {
            await _dbcontext.Users.AddAsync(user);
            await _dbcontext.SaveChangesAsync();
            return user;
        }
    }
}