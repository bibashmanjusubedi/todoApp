using System.ComponentModel.DataAnnotations;

namespace BookTodoAPI.Models;

public class Book
{
    [Key]
    public Guid Id { get; set; }

    public string Title { get; set; }

    public string Author { get; set; }

    public string Genre { get; set; }

    public string Description { get; set; }

    public ICollection<Todo> Todos
    { get; set; } = new List<Todo>();
}