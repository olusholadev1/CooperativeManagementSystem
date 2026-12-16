
using Microsoft.EntityFrameworkCore;
using CooperativeManagementSystem.API.Data;
using CooperativeManagementSystem.API.DTOs;
using CooperativeManagementSystem.API.Interfaces;
using CooperativeManagementSystem.API.Models;

namespace CooperativeManagementSystem.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordService _passwordService;
        private readonly JwtService _jwtService;

        public AuthService(
            ApplicationDbContext context,
            PasswordService passwordService,
            JwtService jwtService)
        {
            _context = context;
            _passwordService = passwordService;
            _jwtService = jwtService;
        }

        public async Task<AuthResponseDto> RegisterAsync(
            RegisterUserDto dto)
        {
            var email = dto.Email.Trim();

            // Check whether email already exists
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

            if (existingUser != null)
            {
                throw new InvalidOperationException(
                    "A user with this email already exists.");
            }

            // Create new user
            var user = new User
            {
                FullName = dto.FullName,
                Email = email,
                MemberId = dto.MemberId,
                Role = "Member"
            };

            // Hash password
            user.PasswordHash =
                _passwordService.HashPassword(user, dto.Password);

            // TEMPORARY DIAGNOSTIC
            Console.WriteLine($"DTO MemberId: {dto.MemberId}");
            Console.WriteLine($"User MemberId: {user.MemberId}");

            // Save user
            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            // Generate JWT
            var token = _jwtService.GenerateToken(user);

            return new AuthResponseDto
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                Token = token
            };
        }

        public async Task<AuthResponseDto> LoginAsync(
            LoginUserDto dto)
        {
            // Find user by email
            var user = await _context.Users
                .FirstOrDefaultAsync(
                    u => u.Email == dto.Email.Trim());

            if (user == null)
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");
            }

            // Verify password
            var isPasswordValid =
                _passwordService.VerifyPassword(
                    user,
                    dto.Password);

            if (!isPasswordValid)
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");
            }

            // Generate JWT
            var token = _jwtService.GenerateToken(user);

            return new AuthResponseDto
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                Token = token
            };
        }
    }
}
