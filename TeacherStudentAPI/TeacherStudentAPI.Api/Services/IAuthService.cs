using TeacherStudentAPI.Api.DTOs.Auth;

namespace TeacherStudentAPI.Api.Services;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}
