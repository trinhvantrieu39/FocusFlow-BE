namespace FocusFlow.API.Models.DTOs
{
    public class AuthResponseDto
    {
        public long UserId { get; set; }
        public string Token { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public DateTime Expiration { get; set; }

        // Optional (nếu bạn dùng refresh token)
        public string? RefreshToken { get; set; }
    }
}
