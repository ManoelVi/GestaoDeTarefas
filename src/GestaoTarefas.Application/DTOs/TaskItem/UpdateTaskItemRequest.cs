using GestaoTarefas.Domain.Enums;

namespace GestaoTarefas.Application.DTOs.TaskItem;

public class UpdateTaskItemRequest
{
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public TaskItemStatus Status { get; set; }
    public TaskPriority Prioridade { get; set; }
    public Guid? AssignedUserId { get; set; }
}
