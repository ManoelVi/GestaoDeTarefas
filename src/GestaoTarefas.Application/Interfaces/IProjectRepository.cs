using GestaoTarefas.Domain.Entities;

namespace GestaoTarefas.Application.Interfaces;

public interface IProjectRepository
{
    Task<List<Project>> GetAllByUserIdAsync(Guid userId);
    Task<Project?> GetByIdAsync(Guid id);
    Task<Project> CreateAsync(Project project);
    Task<Project> UpdateAsync(Project project);
    Task DeleteAsync(Guid id);
}
