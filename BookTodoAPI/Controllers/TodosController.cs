using System.Security.Claims;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using BookTodoAPI.Data;
using BookTodoAPI.DTOs;
using BookTodoAPI.Models;

namespace BookTodoAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TodosController : ControllerBase
{
    private readonly AppDbContext _context;

    public TodosController(
        AppDbContext context)
    {
        _context = context;
    }


    // GET api/todos/my

    [HttpGet("my")]
    public async Task<IActionResult> GetMyTodos()
    {
        var userId =
            User.FindFirst(
                ClaimTypes.NameIdentifier
            )?.Value;

        var todos =
            await _context.Todos
                .Include(t => t.Book)
                .Where(
                    t =>
                        t.UserId
                        .ToString() == userId
                )
                .ToListAsync();

        return Ok(todos);
    }


    // POST api/todos

    [HttpPost]
    public async Task<IActionResult> AddTodo(
        TodoDto dto)
    {
        var userId =
            User.FindFirst(
                ClaimTypes.NameIdentifier
            )?.Value;

        var todo = new Todo
        {
            Id = Guid.NewGuid(),

            UserId =
                Guid.Parse(userId!),

            BookId = dto.BookId,

            Status = dto.Status,

            Notes = dto.Notes
        };

        _context.Todos.Add(todo);

        await _context.SaveChangesAsync();

        return Ok(todo);
    }


    // DELETE api/todos/id

    [HttpDelete("{id}")]
    public async Task<IActionResult>
        DeleteTodo(Guid id)
    {
        var todo =
            await _context.Todos
                .FindAsync(id);

        if (todo == null)
        {
            return NotFound();
        }

        _context.Todos.Remove(todo);

        await _context.SaveChangesAsync();

        return Ok(
            "Todo deleted"
        );
    }
}