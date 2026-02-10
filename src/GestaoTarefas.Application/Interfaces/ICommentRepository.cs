using GestaoTarefas.Domain.Entities;

namespace GestaoTarefas.Application.Interfaces;

public interface ICommentRepository
{
    Task<List<Comment>> GetAllByTaskItemIdAsync(Guid taskItemId);
    Task<Comment> CreateAsync(Comment comment);
    Task DeleteAsync(Guid id);
}
