using BackendServiceHub.Models;
using BackendServiceHub.DTOs.User.Requests;
using BackendServiceHub.DTOs.User.Responses;   
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BackendServiceHub.Services.Interfaces
{
    public interface IUserService : IBaseService<User>
    {
        Task<User> GetUserDetailsAsync(int userId);
        Task<UserResponse> AddUserAsync(UserCreateRequest newUser);
        Task<UserResponse> UpdateUserAsync(int userId, UserUpdateRequest updatedUser);
    }
}