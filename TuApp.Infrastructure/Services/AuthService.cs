using TuApp.Application.DTOs;
using TuApp.Application.Interfaces;
using TuApp.Infrastructure.Models;
using TuApp.Infrastructure.UnitOfWork.Interfaces;

namespace TuApp.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtService _jwtService;

    public AuthService(IUnitOfWork unitOfWork, IJwtService jwtService)
    {
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
    }

    public async Task<LoginResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        var existingUser = await _unitOfWork.Users
            .FirstOrDefaultAsync(u => u.Username == request.Username);

        if (existingUser != null)
        {
            return new LoginResponseDto
            {
                Success = false,
                Message = "El usuario ya existe."
            };
        }

        var user = new User
        {
            UserId = Guid.NewGuid(),
            Username = request.Username,
            Email = request.Email,
            PasswordHash = PasswordHasherService.HashPassword(request.Password),
            CreatedAt = DateTime.Now
        };

        var role = await _unitOfWork.Roles
            .FirstOrDefaultAsync(r => r.RoleName == "User");

        if (role == null)
        {
            role = new Role
            {
                RoleId = Guid.NewGuid(),
                RoleName = "User"
            };

            await _unitOfWork.Roles.AddAsync(role);
        }

        await _unitOfWork.Users.AddAsync(user);

        var userRole = new UserRole
        {
            UserId = user.UserId,
            RoleId = role.RoleId,
            AssignedAt = DateTime.Now
        };

        await _unitOfWork.UserRoles.AddAsync(userRole);

        await _unitOfWork.SaveChangesAsync();

        var token = _jwtService.GenerateToken(
            user.UserId,
            user.Username,
            role.RoleName
        );

        return new LoginResponseDto
        {
            Success = true,
            Message = "Usuario registrado correctamente.",
            Token = token,
            Username = user.Username,
            Role = role.RoleName
        };
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
    {
        var user = await _unitOfWork.Users
            .FirstOrDefaultAsync(u => u.Username == request.Username);

        if (user == null)
        {
            return new LoginResponseDto
            {
                Success = false,
                Message = "Usuario o contraseña incorrectos."
            };
        }

        var passwordValid = PasswordHasherService.VerifyPassword(
            request.Password,
            user.PasswordHash
        );

        if (!passwordValid)
        {
            return new LoginResponseDto
            {
                Success = false,
                Message = "Usuario o contraseña incorrectos."
            };
        }

        var userRole = await _unitOfWork.UserRoles
            .FirstOrDefaultAsync(ur => ur.UserId == user.UserId);

        var roleName = "User";

        if (userRole != null)
        {
            var role = await _unitOfWork.Roles
                .FirstOrDefaultAsync(r => r.RoleId == userRole.RoleId);

            if (role != null)
            {
                roleName = role.RoleName;
            }
        }

        var token = _jwtService.GenerateToken(
            user.UserId,
            user.Username,
            roleName
        );

        return new LoginResponseDto
        {
            Success = true,
            Message = "Inicio de sesión correcto.",
            Token = token,
            Username = user.Username,
            Role = roleName
        };
    }
}