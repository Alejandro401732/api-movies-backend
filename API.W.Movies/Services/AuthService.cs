using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using API.W.Movies.DAL.Models;
using API.W.Movies.DAL.Models.Dtos;
using API.W.Movies.Repository.IRepository;
using API.W.Movies.Services.IServices;
using AutoMapper;
using Microsoft.IdentityModel.Tokens;

namespace API.W.Movies.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        public AuthService(
            IUserRepository userRepository,
            IMapper mapper,
            IConfiguration configuration)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _configuration = configuration;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            if (await _userRepository.UsernameExistsAsync(dto.Username))
            {
                throw new InvalidOperationException($"Ya existe un usuario con el nombre '{dto.Username}'.");
            }

            if (await _userRepository.EmailExistsAsync(dto.Email))
            {
                throw new InvalidOperationException($"Ya existe un usuario con el correo '{dto.Email}'.");
            }

            var user = new User
            {
                Username = dto.Username.Trim(),
                Email = dto.Email.Trim(),
                FullName = dto.FullName?.Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            };

            var created = await _userRepository.CreateUserAsync(user);
            if (!created)
            {
                throw new Exception("No fue posible crear el usuario.");
            }

            return BuildAuthResponse(user);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _userRepository.GetUserByUsernameOrEmailAsync(dto.UsernameOrEmail);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Usuario o contraseña incorrectos.");
            }

            return BuildAuthResponse(user);
        }

        public async Task<UserDto> GetCurrentUserAsync(int userId)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null)
            {
                throw new InvalidOperationException("No se encontró el usuario.");
            }

            return _mapper.Map<UserDto>(user);
        }

        private AuthResponseDto BuildAuthResponse(User user)
        {
            var (token, expiresAt) = GenerateJwtToken(user);
            return new AuthResponseDto
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = _mapper.Map<UserDto>(user),
            };
        }

        private (string Token, DateTime ExpiresAt) GenerateJwtToken(User user)
        {
            var jwtSection = _configuration.GetSection("Jwt");
            var secret = jwtSection["Secret"] ?? throw new InvalidOperationException("Falta configuración 'Jwt:Secret'.");
            var issuer = jwtSection["Issuer"] ?? "API.W.Movies";
            var audience = jwtSection["Audience"] ?? "API.W.Movies.Clients";
            var expiresMinutes = int.TryParse(jwtSection["ExpiresMinutes"], out var m) ? m : 60 * 24;

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role ?? "User"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiresAt = DateTime.UtcNow.AddMinutes(expiresMinutes);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: creds);

            return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
        }
    }
}
