using System.ComponentModel.DataAnnotations;

namespace BookTodoAPI.Models;

public class Todo
{
    [Key]
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid BookId { get; set; }

    public string Status { get; set; }

    public string Notes { get; set; }

    public User User { get; set; }

    public Book Book { get; set; }
}