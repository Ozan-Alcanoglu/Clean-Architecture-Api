using BackendServiceHub.Models;
using BackendServiceHub.Services.Interfaces;
using BackendServiceHub.Data.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BackendServiceHub.Data;
using BackendServiceHub.DTOs.User.Requests;
using BackendServiceHub.DTOs.User.Responses;
using BackendServiceHub.DTOs.Auth.Requests;
using BackendServiceHub.Data.Repositories;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace BackendServiceHub.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public AuthService(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        public async Task<string> GenerateTokenAsync(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["JwtSettings:SecretKey"]);
            
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Username)
                }),
                Expires = DateTime.UtcNow.AddHours(1),
                Issuer = _configuration["JwtSettings:Issuer"],      
                Audience = _configuration["JwtSettings:Audience"], 
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }


        public async Task<bool> ValidateUserCredentialsAsync(string username, string password)
        {
            var user = await _userRepository.GetByUsernameAsync(username);
            if (user == null)
            {
                return false;
            }

            // Here you would normally hash the password and compare it to the stored hash
            return user.Password == password; // Simplified for demonstration purposes
        }

        public async Task<UserResponse> RegisterUserAsync(RegisterRequest registerRequest)
        {
            var existingUser = await _userRepository.GetByUsernameAsync(registerRequest.Username);
            if (existingUser != null)
            {
                throw new Exception("Username already exists");
            }

            var user = new User
            {
                Username = registerRequest.Username,
                Email = registerRequest.Email,
                Password = registerRequest.Password // In a real app, hash the password
            };

            return new UserResponse
            {
                UserId = user.Id,
                Username = registerRequest.Username,
                Email = registerRequest.Email
            };
        }

        public async Task<bool> LogoutAsync(ClaimsPrincipal user)
        {
            // In a stateless JWT setup, logout can be handled on the client side by deleting the token.
            // Optionally, you could implement token blacklisting here.
            await Task.CompletedTask;
            return true;
        }

        public async Task<string> LoginAsync(LoginRequest loginRequest)
        {
            var isValid = await ValidateUserCredentialsAsync(loginRequest.Username, loginRequest.Password);
            if (!isValid)
            {
                throw new Exception("Invalid username or password");
            }

            var token = GenerateTokenAsync(new User { Username = loginRequest.Username });
            // In a real application, you might return a token or set a cookie here.
            await Task.CompletedTask;
            return await token;
        }
    }
}   