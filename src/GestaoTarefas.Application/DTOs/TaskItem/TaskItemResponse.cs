using GestaoTarefas.Domain.Enums;

namespace GestaoTarefas.Application.DTOs.TaskItem;

public class TaskItemResponse
{
    public Guid Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public TaskItemStatus Status { get; set; }
    public TaskPriority Prioridade { get; set; }
    public Guid ProjectId { get; set; }
    public Guid? AssignedUserId { get; set; }
    public string? AssignedUserNome { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int TotalComments { get; set; }
}
