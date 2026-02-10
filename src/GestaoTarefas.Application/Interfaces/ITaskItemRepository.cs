using GestaoTarefas.Domain.Entities;
using GestaoTarefas.Domain.Enums;

namespace GestaoTarefas.Application.Interfaces;

public interface ITaskItemRepository
{
    Task<List<TaskItem>> GetAllByProjectIdAsync(Guid projectId);
    Task<List<TaskItem>> GetByStatusAsync(Guid projectId, TaskItemStatus status);
    Task<TaskItem?> GetByIdAsync(Guid id);
    Task<TaskItem> CreateAsync(TaskItem taskItem);
    Task<TaskItem> UpdateAsync(TaskItem taskItem);
    Task DeleteAsync(Guid id);
}
