namespace GestaoTarefas.Domain.Entities;

public class Comment
{
    public Guid Id { get; set; }
    public string Conteudo { get; set; } = string.Empty;
    public Guid TaskItemId { get; set; }
    public Guid UserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public TaskItem TaskItem { get; set; } = null!;
    public User User { get; set; } = null!;
}
