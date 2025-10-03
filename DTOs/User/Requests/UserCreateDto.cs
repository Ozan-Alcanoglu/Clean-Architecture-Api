using System;

namespace BackendServiceHub.DTOs.User.Requests
{
    public class UserCreateRequest
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}