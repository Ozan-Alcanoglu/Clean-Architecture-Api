using BackendServiceHub.Controllers.Interfaces;
using BackendServiceHub.Services.Interfaces;
using BackendServiceHub.Models;
using BackendServiceHub.DTOs.Auth.Requests;
using Microsoft.AspNetCore.Mvc;
using System;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;

namespace BackendServiceHub.Controllers.Implementations
{

    public class AuthController : BaseController<User>, IAuthController
    {

        private readonly IAuthService _authService;
        private readonly IUserService _userService;

        public AuthController(IAuthService authService, IUserService userService, IBaseService<User> baseService) : base(baseService)
        {
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        }


        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync([FromBody] LoginRequest loginRequest)
        {
            try
            {
                var token = await _authService.LoginAsync(loginRequest);
                return Ok(new { Token = token });
            }
            catch (Exception ex)
            {
                return Unauthorized(new { Message = ex.Message });
            }
        }

        [HttpPost("register-user")]
        public async Task<IActionResult> RegisterUserAsync(RegisterRequest newUser)
        {
            _authService.RegisterUserAsync(newUser);

            return Ok(new { Message = "Kullanıcı başarıyla kaydedildi" });
        }

        [HttpPost("logout")]
        [Authorize] // Sadece giriş yapmış kullanıcılar çıkış yapabilir
        public async Task<IActionResult> LogoutAsync()
        {
            await _authService.LogoutAsync(HttpContext.User);
            return Ok(new { Message = "Çıkış başarılı" });
        }
    }
}