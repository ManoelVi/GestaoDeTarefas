using GestaoTarefas.Application.DTOs.TaskItem;
using GestaoTarefas.Application.Interfaces;
using GestaoTarefas.Domain.Entities;
using GestaoTarefas.Domain.Enums;

namespace GestaoTarefas.Application.Services;

public class TaskItemService : ITaskItemService
{
    private readonly ITaskItemRepository _taskItemRepository;

    public TaskItemService(ITaskItemRepository taskItemRepository)
    {
        _taskItemRepository = taskItemRepository;
    }

    public async Task<List<TaskItemResponse>> GetAllByProjectAsync(Guid projectId)
    {
        var tasks = await _taskItemRepository.GetAllByProjectIdAsync(projectId);
        return tasks.Select(MapToResponse).ToList();
    }

    public async Task<List<TaskItemResponse>> GetByStatusAsync(Guid projectId, TaskItemStatus status)
    {
        var tasks = await _taskItemRepository.GetByStatusAsync(projectId, status);
        return tasks.Select(MapToResponse).ToList();
    }

    public async Task<TaskItemResponse?> GetByIdAsync(Guid id)
    {
        var task = await _taskItemRepository.GetByIdAsync(id);
        return task is null ? null : MapToResponse(task);
    }

    public async Task<TaskItemResponse> CreateAsync(Guid projectId, CreateTaskItemRequest request)
    {
        var taskItem = new TaskItem
        {
            Id = Guid.NewGuid(),
            Titulo = request.Titulo,
            Descricao = request.Descricao,
            Status = TaskItemStatus.Todo,
            Prioridade = request.Prioridade,
            ProjectId = projectId,
            AssignedUserId = request.AssignedUserId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _taskItemRepository.CreateAsync(taskItem);
        return MapToResponse(taskItem);
    }

    public async Task<TaskItemResponse> UpdateAsync(Guid id, UpdateTaskItemRequest request)
    {
        var taskItem = await _taskItemRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Tarefa não encontrada.");

        taskItem.Titulo = request.Titulo;
        taskItem.Descricao = request.Descricao;
        taskItem.Status = request.Status;
        taskItem.Prioridade = request.Prioridade;
        taskItem.AssignedUserId = request.AssignedUserId;

        await _taskItemRepository.UpdateAsync(taskItem);
        return MapToResponse(taskItem);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _taskItemRepository.DeleteAsync(id);
    }

    private static TaskItemResponse MapToResponse(TaskItem task) => new()
    {
        Id = task.Id,
        Titulo = task.Titulo,
        Descricao = task.Descricao,
        Status = task.Status,
        Prioridade = task.Prioridade,
        ProjectId = task.ProjectId,
        AssignedUserId = task.AssignedUserId,
        AssignedUserNome = task.AssignedUser?.Nome,
        CreatedAt = task.CreatedAt,
        UpdatedAt = task.UpdatedAt,
        TotalComments = task.Comments?.Count ?? 0
    };
}
