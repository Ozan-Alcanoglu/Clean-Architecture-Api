using BackendServiceHub.Models;
using BackendServiceHub.DTOs.User.Requests;
using BackendServiceHub.DTOs.User.Responses;
using BackendServiceHub.DTOs.Auth.Requests;   
using System.Threading.Tasks;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace BackendServiceHub.Services.Interfaces
{
    public interface IAuthService
    {
        Task<string> GenerateTokenAsync(User user);
        Task<bool> ValidateUserCredentialsAsync(string username, string password);
        Task<UserResponse> RegisterUserAsync(RegisterRequest registerRequest);
        Task<bool> LogoutAsync(ClaimsPrincipal user);
        Task<string> LoginAsync(LoginRequest loginRequest);
    }
}