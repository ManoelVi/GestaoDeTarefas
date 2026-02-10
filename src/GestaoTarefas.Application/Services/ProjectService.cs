using GestaoTarefas.Application.DTOs.Project;
using GestaoTarefas.Application.Interfaces;
using GestaoTarefas.Domain.Entities;

namespace GestaoTarefas.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;

    public ProjectService(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<List<ProjectResponse>> GetAllByUserAsync(Guid userId)
    {
        var projects = await _projectRepository.GetAllByUserIdAsync(userId);
        return projects.Select(MapToResponse).ToList();
    }

    public async Task<ProjectResponse?> GetByIdAsync(Guid id)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        return project is null ? null : MapToResponse(project);
    }

    public async Task<ProjectResponse> CreateAsync(Guid userId, CreateProjectRequest request)
    {
        var project = new Project
        {
            Id = Guid.NewGuid(),
            Nome = request.Nome,
            Descricao = request.Descricao,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        await _projectRepository.CreateAsync(project);
        return MapToResponse(project);
    }

    public async Task<ProjectResponse> UpdateAsync(Guid id, UpdateProjectRequest request)
    {
        var project = await _projectRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Projeto não encontrado.");

        project.Nome = request.Nome;
        project.Descricao = request.Descricao;

        await _projectRepository.UpdateAsync(project);
        return MapToResponse(project);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _projectRepository.DeleteAsync(id);
    }

    private static ProjectResponse MapToResponse(Project project) => new()
    {
        Id = project.Id,
        Nome = project.Nome,
        Descricao = project.Descricao,
        CreatedAt = project.CreatedAt,
        TotalTasks = project.Tasks?.Count ?? 0
    };
}
