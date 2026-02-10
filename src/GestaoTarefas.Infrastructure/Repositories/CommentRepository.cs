using GestaoTarefas.Application.Interfaces;
using GestaoTarefas.Domain.Entities;
using GestaoTarefas.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestaoTarefas.Infrastructure.Repositories;

public class CommentRepository : ICommentRepository
{
    private readonly AppDbContext _context;

    public CommentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Comment>> GetAllByTaskItemIdAsync(Guid taskItemId)
        => await _context.Comments
            .Where(c => c.TaskItemId == taskItemId)
            .Include(c => c.User)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

    public async Task<Comment> CreateAsync(Comment comment)
    {
        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();
        return comment;
    }

    public async Task DeleteAsync(Guid id)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment is not null)
        {
            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();
        }
    }
}
