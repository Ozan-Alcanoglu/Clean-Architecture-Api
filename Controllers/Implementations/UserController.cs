using BackendServiceHub.Controllers.Interfaces;
using BackendServiceHub.Models; 
using BackendServiceHub.Services.Interfaces;
using BackendServiceHub.DTOs.User.Requests;
using BackendServiceHub.DTOs.User.Responses;
using BackendServiceHub.DTOs.Auth.Requests;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace BackendServiceHub.Controllers.Implementations
{
    public class UserController : BaseController<User>, IUserController
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService, IBaseService<User> baseService) : base(baseService)
        {
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        }

        [HttpGet("user-profile")]
        public async Task<IActionResult> GetUserProfileAsync(int userId)
        {
            try
            {
                var user = await _userService.GetUserDetailsAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "User not found" });
                }
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving user profile", error = ex.Message });
            }
        }

        [HttpPost("add-user")]
        public async Task<IActionResult> AddUserAsync([FromBody] UserCreateRequest newUser)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _userService.AddUserAsync(newUser);
                return CreatedAtAction(nameof(GetUserProfileAsync), new { userId = result.UserId }, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while adding user", error = ex.Message });
            }
        }

        [HttpPut("update-user-profile/{userId}")]
        public async Task<IActionResult> UpdateUserProfileAsync(int userId, [FromBody] UserUpdateRequest updatedProfile)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _userService.UpdateUserAsync(userId, updatedProfile);
                if (result == null)
                {
                    return NotFound(new { message = "User not found" });
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating user profile", error = ex.Message });
            }
        }

        [HttpGet("user-details/{userId}")]
        public async Task<IActionResult> GetUserDetailsAsync(int userId)
        {
            try
            {
                var user = await _userService.GetUserDetailsAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "User not found" });
                }
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving user details", error = ex.Message });
            }
        }

        [HttpPut("update-user/{userId}")]
        public async Task<IActionResult> UpdateUserAsync(int userId, [FromBody] UserUpdateRequest updatedUser)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _userService.UpdateUserAsync(userId, updatedUser);
                if (result == null)
                {
                    return NotFound(new { message = "User not found" });
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating user", error = ex.Message });
            }
        }

        [HttpGet("get-all")]
        [Authorize]
        public async Task<IActionResult> GetAllUsersAsync()
        {
            try
            {
                var users = await baseService.GetAllAsync();
                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving users", error = ex.Message });
            }
        }
    }
}