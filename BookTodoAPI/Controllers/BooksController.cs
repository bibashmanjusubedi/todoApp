using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using BookTodoAPI.Data;
using BookTodoAPI.DTOs;
using BookTodoAPI.Models;

namespace BookTodoAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _context;

    public BooksController(
        AppDbContext context)
    {
        _context = context;
    }


    // GET api/books

    [Authorize]

    [HttpGet]
    public async Task<IActionResult> GetBooks()
    {
        var books =
            await _context.Books
                .ToListAsync();

        return Ok(books);
    }


    // POST api/books

    [Authorize(Roles = "Admin")]

    [HttpPost]
    public async Task<IActionResult> AddBook(
        BookDto dto)
    {
        var book = new Book
        {
            Id = Guid.NewGuid(),

            Title = dto.Title,

            Author = dto.Author,

            Genre = dto.Genre,

            Description =
                dto.Description
        };

        _context.Books.Add(book);

        await _context.SaveChangesAsync();

        return Ok(book);
    }


    // DELETE api/books/id

    [Authorize(Roles = "Admin")]

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(
        Guid id)
    {
        var book =
            await _context.Books
                .FindAsync(id);

        if (book == null)
        {
            return NotFound();
        }

        _context.Books.Remove(book);

        await _context.SaveChangesAsync();

        return Ok(
            "Book deleted"
        );
    }
}