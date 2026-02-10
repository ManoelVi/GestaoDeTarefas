using GestaoTarefas.Application.DTOs.TaskItem;
using GestaoTarefas.Domain.Enums;

namespace GestaoTarefas.Application.Interfaces;

public interface ITaskItemService
{
    Task<List<TaskItemResponse>> GetAllByProjectAsync(Guid projectId);
    Task<List<TaskItemResponse>> GetByStatusAsync(Guid projectId, TaskItemStatus status);
    Task<TaskItemResponse?> GetByIdAsync(Guid id);
    Task<TaskItemResponse> CreateAsync(Guid projectId, CreateTaskItemRequest request);
    Task<TaskItemResponse> UpdateAsync(Guid id, UpdateTaskItemRequest request);
    Task DeleteAsync(Guid id);
}
