using GestaoTarefas.Application.DTOs.Comment;

namespace GestaoTarefas.Application.Interfaces;

public interface ICommentService
{
    Task<List<CommentResponse>> GetAllByTaskItemAsync(Guid taskItemId);
    Task<CommentResponse> CreateAsync(Guid taskItemId, Guid userId, CreateCommentRequest request);
    Task DeleteAsync(Guid id);
}
