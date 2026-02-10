using GestaoTarefas.Domain.Enums;

namespace GestaoTarefas.Domain.Entities;

public class TaskItem
{
    public Guid Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Todo;
    public TaskPriority Prioridade { get; set; } = TaskPriority.Medium;
    public Guid ProjectId { get; set; }
    public Guid? AssignedUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Project Project { get; set; } = null!;
    public User? AssignedUser { get; set; }
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
