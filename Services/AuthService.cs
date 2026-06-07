using AvanceWayze.DTOs;
using AvanceWayze.Helpers;
using AvanceWayze.Models;
using AvanceWayze.Repositories;

namespace AvanceWayze.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepo;
    private readonly JwtHelper _jwtHelper;

    public AuthService(IUserRepository userRepo, JwtHelper jwtHelper)
    {
        _userRepo = userRepo;
        _jwtHelper = jwtHelper;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (await _userRepo.EmailExistsAsync(request.Email))
        {
            return new AuthResponse { Success = false, Message = "El email ya está registrado." };
        }

        var user = new User
        {
            Name = request.Name,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            CreatedAt = DateTime.UtcNow
        };

        var created = await _userRepo.CreateAsync(user);
        var token = _jwtHelper.GenerateToken(created.Id, created.Name, created.Email);

        return new AuthResponse
        {
            Success = true,
            Message = "Usuario registrado exitosamente.",
            Token = token,
            User = new UserInfo { Id = created.Id, Name = created.Name, Email = created.Email }
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userRepo.GetByEmailAsync(request.Email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return new AuthResponse { Success = false, Message = "Email o contraseña incorrectos." };
        }

        var token = _jwtHelper.GenerateToken(user.Id, user.Name, user.Email);

        return new AuthResponse
        {
            Success = true,
            Message = "Inicio de sesión exitoso.",
            Token = token,
            User = new UserInfo { Id = user.Id, Name = user.Name, Email = user.Email }
        };
    }
}
