using BackendServiceHub.Models;
using BackendServiceHub.Services.Interfaces;
using BackendServiceHub.Data.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BackendServiceHub.DTOs.User.Requests;
using BackendServiceHub.DTOs.User.Responses;
namespace BackendServiceHub.Services.Implementations
{
    public class UserService : BaseService<User>, IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository, IBaseRepository<User> baseRepository) 
            : base(baseRepository)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        }

        public async Task<User> GetUserDetailsAsync(int userId)
        {
            return await GetByIdAsync(userId);
        }

        public async Task<UserResponse> AddUserAsync(UserCreateRequest newUser)
        {
            var user = new User
            {
                Username = newUser.Username,
                Email = newUser.Email,
                Password = newUser.Password
            };

            await _userRepository.AddAsync(user);

            return new UserResponse
            {
                UserId = user.Id,
                Username = newUser.Username,
                Email = newUser.Email
            };
        }


        public async Task<UserResponse> UpdateUserAsync(int userId, UserUpdateRequest updatedUser)
        {
            var existingUser = await GetByIdAsync(userId);
            if (existingUser == null)
            {
                throw new Exception("User not found");
            }

            existingUser.Username = updatedUser.Username;
            existingUser.Email = updatedUser.Email;
        
            _userRepository.UpdateAsync(existingUser);

            return new UserResponse
            {
                Username = updatedUser.Username,
                Email = updatedUser.Email
            };
        }
    }
}