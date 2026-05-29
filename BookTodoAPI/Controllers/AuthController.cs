using Microsoft.AspNetCore.Mvc;

using BookTodoAPI.DTOs;
using BookTodoAPI.Services;

namespace BookTodoAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(
        AuthService authService)
    {
        _authService = authService;
    }

    // POST: api/auth/register

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        RegisterDto dto)
    {
        var result =
            await _authService.Register(dto);

        if (result == "Email already exists")
        {
            return BadRequest(
                new
                {
                    message = result
                }
            );
        }

        return Ok(
            new
            {
                message = result
            }
        );
    }


    // POST: api/auth/login

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginDto dto)
    {
        var result =
            await _authService.Login(dto);

        if (result == null)
        {
            return Unauthorized(
                new
                {
                    message =
                        "Invalid email or password"
                }
            );
        }

        return Ok(result);
    }
}