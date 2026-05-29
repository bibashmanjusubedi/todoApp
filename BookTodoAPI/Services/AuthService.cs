using BCrypt.Net;
using Microsoft.EntityFrameworkCore;

using BookTodoAPI.Data;
using BookTodoAPI.DTOs;
using BookTodoAPI.Models;

namespace BookTodoAPI.Services;

public class AuthService
{
    private readonly AppDbContext _context;

    private readonly JwtService _jwtService;

    public AuthService(
        AppDbContext context,
        JwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }


    // REGISTER

    public async Task<string> Register(
        RegisterDto dto)
    {
        var existingUser =
            await _context.Users
                .FirstOrDefaultAsync(
                    u => u.Email == dto.Email
                );

        if (existingUser != null)
        {
            return "Email already exists";
        }

        var user = new User
        {
            Id = Guid.NewGuid(),

            Username = dto.Username,

            Email = dto.Email,

            PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(
                    dto.Password
                ),

            Role = "User"
        };

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        return "Registration successful";
    }


    // LOGIN

    public async Task<object?> Login(
        LoginDto dto)
    {
        var user =
            await _context.Users
                .FirstOrDefaultAsync(
                    u => u.Email == dto.Email
                );

        if (user == null)
        {
            return null;
        }

        bool validPassword =
            BCrypt.Net.BCrypt.Verify(
                dto.Password,
                user.PasswordHash
            );

        if (!validPassword)
        {
            return null;
        }

        var token =
            _jwtService.GenerateToken(
                user
            );

        return new
        {
            token,
            username = user.Username,
            role = user.Role
        };
    }
}