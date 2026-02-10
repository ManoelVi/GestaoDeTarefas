using GestaoTarefas.Application.DTOs.Project;

namespace GestaoTarefas.Application.Interfaces;

public interface IProjectService
{
    Task<List<ProjectResponse>> GetAllByUserAsync(Guid userId);
    Task<ProjectResponse?> GetByIdAsync(Guid id);
    Task<ProjectResponse> CreateAsync(Guid userId, CreateProjectRequest request);
    Task<ProjectResponse> UpdateAsync(Guid id, UpdateProjectRequest request);
    Task DeleteAsync(Guid id);
}
