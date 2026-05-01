namespace UserRegistrationAPI.DTOs
{
    public class UserDto
    {
        public class LoginRequest { public string LoginName { get; set; } public string Password { get; set; } }
        public class CredentialsResponse { public string LoginName { get; set; } public string Password { get; set; } }
    }
}
