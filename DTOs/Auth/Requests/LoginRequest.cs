using System;

namespace BackendServiceHub.DTOs.Auth.Requests
{
    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}