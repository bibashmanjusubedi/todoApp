namespace BookTodoAPI.DTOs;

public class TodoDto
{
    public Guid BookId { get; set; }

    public string Status { get; set; }
        = string.Empty;

    public string Notes { get; set; }
        = string.Empty;
}