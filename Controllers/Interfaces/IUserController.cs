using BackendServiceHub.Models;
using BackendServiceHub.DTOs.User.Requests;
using BackendServiceHub.DTOs.User.Responses;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace BackendServiceHub.Controllers.Interfaces
{
    public interface IUserController : IBaseController<User>
    {
        [HttpGet("user-details/{userId}")]
        Task<IActionResult> GetUserDetailsAsync(int userId);

        [HttpPost("add-user")]
        Task<IActionResult> AddUserAsync([FromBody] UserCreateRequest newUser);

        [HttpPut("update-user/{userId}")]
        Task<IActionResult> UpdateUserAsync(int userId, [FromBody] UserUpdateRequest updatedUser);
        
        [HttpGet("get-all")]
        Task<IActionResult> GetAllUsersAsync();
    }
}