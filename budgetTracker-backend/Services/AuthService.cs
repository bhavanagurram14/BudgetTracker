using BudgetWise.API.DTOs;
using BudgetWise.API.Helpers;
using BudgetWise.API.Models;
using BudgetWise.API.Repositories;

namespace BudgetWise.API.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHelper _passwordHelper;
    private readonly IJwtHelper _jwtHelper;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHelper passwordHelper,
        IJwtHelper jwtHelper)
    {
        _userRepository = userRepository;
        _passwordHelper = passwordHelper;
        _jwtHelper = jwtHelper;
    }

    public async Task<AuthResponseDto?> RegisterAsync(RegisterDto registerDto)
    {
        // Check if email already exists
        if (await _userRepository.EmailExistsAsync(registerDto.Email))
        {
            return null;
        }

        // Create new user
        var user = new User
        {
            FullName = registerDto.FullName,
            Email = registerDto.Email,
            PasswordHash = _passwordHelper.HashPassword(registerDto.Password)
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        // Generate token
        var token = _jwtHelper.GenerateToken(user.Id, user.Email);

        return new AuthResponseDto
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Token = token
        };
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto loginDto)
    {
        // Find user by email
        var user = await _userRepository.GetByEmailAsync(loginDto.Email);
        if (user == null)
        {
            return null;
        }

        // Verify password
        if (!_passwordHelper.VerifyPassword(loginDto.Password, user.PasswordHash))
        {
            return null;
        }

        // Generate token
        var token = _jwtHelper.GenerateToken(user.Id, user.Email);

        return new AuthResponseDto
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Token = token
        };
    }
}
