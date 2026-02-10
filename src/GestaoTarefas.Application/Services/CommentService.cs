using GestaoTarefas.Application.DTOs.Comment;
using GestaoTarefas.Application.Interfaces;
using GestaoTarefas.Domain.Entities;

namespace GestaoTarefas.Application.Services;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _commentRepository;

    public CommentService(ICommentRepository commentRepository)
    {
        _commentRepository = commentRepository;
    }

    public async Task<List<CommentResponse>> GetAllByTaskItemAsync(Guid taskItemId)
    {
        var comments = await _commentRepository.GetAllByTaskItemIdAsync(taskItemId);
        return comments.Select(MapToResponse).ToList();
    }

    public async Task<CommentResponse> CreateAsync(Guid taskItemId, Guid userId, CreateCommentRequest request)
    {
        var comment = new Comment
        {
            Id = Guid.NewGuid(),
            Conteudo = request.Conteudo,
            TaskItemId = taskItemId,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        await _commentRepository.CreateAsync(comment);
        return MapToResponse(comment);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _commentRepository.DeleteAsync(id);
    }

    private static CommentResponse MapToResponse(Comment comment) => new()
    {
        Id = comment.Id,
        Conteudo = comment.Conteudo,
        UserId = comment.UserId,
        UserNome = comment.User?.Nome ?? string.Empty,
        CreatedAt = comment.CreatedAt
    };
}
