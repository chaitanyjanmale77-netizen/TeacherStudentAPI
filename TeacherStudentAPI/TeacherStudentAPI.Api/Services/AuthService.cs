using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TeacherStudentAPI.Api.Common;
using TeacherStudentAPI.Api.DTOs.Auth;
using TeacherStudentAPI.Api.Entities;


namespace TeacherStudentAPI.Api.Services;

public class AuthService : IAuthService
{
    private readonly IGenricRepository<User> _userRepository;
    private readonly JwtSettings _jwtSettings;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IGenricRepository<User> userRepository, IOptions<JwtSettings> jwtOptions, ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _jwtSettings = jwtOptions.Value;
        _logger = logger;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var exists = await _userRepository.ExistsAsync(u => u.Email == dto.Email);
        if (exists)
        {
            _logger.LogWarning("Attempted to register duplicate email {Email}", dto.Email);
            throw new InvalidOperationException($"A user with email '{dto.Email}' already exists.");
        }

        if (!Enum.TryParse<UserRole>(dto.Role, ignoreCase: true, out var parsedRole))
        {
            throw new InvalidOperationException("Role must be either 'Teacher' or 'Student'.");
        }

        var user = new User
        {
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = parsedRole
        };

        await _userRepository.AddAsync(user);
        _logger.LogInformation("Registered new user {Email} with role {Role}", user.Email, user.Role);

        return GenerateToken(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = (await _userRepository.GetAllByAsync()).FirstOrDefault(u => u.Email == dto.Email);

        if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            _logger.LogWarning("Failed login attempt for {Email}", dto.Email);
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        _logger.LogInformation("User {Email} logged in", user.Email);
        return GenerateToken(user);
    }

    private AuthResponseDto GenerateToken(User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: creds
        );

        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Email = user.Email,
            Role = user.Role.ToString(),
            ExpiresAt = expiresAt
        };
    }
}
