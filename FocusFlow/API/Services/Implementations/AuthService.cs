using FocusFlow.API.Helpers;
using FocusFlow.API.Models.DTOs;
using FocusFlow.API.Models.Requests;
using FocusFlow.API.Repositories.Interfaces;
using FocusFlow.API.Services.Interfaces;

namespace FocusFlow.API.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly JwtHelper _jwtHelper;

        public AuthService(IUserRepository userRepo, JwtHelper jwtHelper)
        {
            _userRepo = userRepo;
            _jwtHelper = jwtHelper;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequest request)
        {
            var user = await _userRepo.GetByEmailAsync(request.Email);

            if (user == null)
                throw new Exception("User not found");

            if (!PasswordHasher.Verify(request.Password, user.PasswordHash))
                throw new Exception("Invalid password");

            var token = _jwtHelper.GenerateToken(user);

            return new AuthResponseDto
            {
                Token = token,
                Email = user.Email
            };
        }
    }
}
