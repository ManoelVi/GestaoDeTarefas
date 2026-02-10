using GestaoTarefas.Domain.Enums;

namespace GestaoTarefas.Application.DTOs.TaskItem;

public class CreateTaskItemRequest
{
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public TaskPriority Prioridade { get; set; } = TaskPriority.Medium;
    public Guid? AssignedUserId { get; set; }
}
