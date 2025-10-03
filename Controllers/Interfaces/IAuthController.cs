using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using BackendServiceHub.DTOs.Auth.Requests;
using System;

namespace BackendServiceHub.Controllers.Interfaces
{
    public interface IAuthController
    {
        Task<IActionResult> LoginAsync(LoginRequest loginRequest);
        Task<IActionResult> RegisterUserAsync(RegisterRequest newUser);
        Task<IActionResult> LogoutAsync();
    }
}