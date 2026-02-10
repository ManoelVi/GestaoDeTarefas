using GestaoTarefas.Application.Interfaces;
using GestaoTarefas.Domain.Entities;
using GestaoTarefas.Domain.Enums;
using GestaoTarefas.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestaoTarefas.Infrastructure.Repositories;

public class TaskItemRepository : ITaskItemRepository
{
    private readonly AppDbContext _context;

    public TaskItemRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TaskItem>> GetAllByProjectIdAsync(Guid projectId)
        => await _context.TaskItems
            .Where(t => t.ProjectId == projectId)
            .Include(t => t.AssignedUser)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

    public async Task<List<TaskItem>> GetByStatusAsync(Guid projectId, TaskItemStatus status)
        => await _context.TaskItems
            .Where(t => t.ProjectId == projectId && t.Status == status)
            .Include(t => t.AssignedUser)
            .ToListAsync();

    public async Task<TaskItem?> GetByIdAsync(Guid id)
        => await _context.TaskItems
            .Include(t => t.Comments)
            .Include(t => t.AssignedUser)
            .FirstOrDefaultAsync(t => t.Id == id);

    public async Task<TaskItem> CreateAsync(TaskItem taskItem)
    {
        _context.TaskItems.Add(taskItem);
        await _context.SaveChangesAsync();
        return taskItem;
    }

    public async Task<TaskItem> UpdateAsync(TaskItem taskItem)
    {
        taskItem.UpdatedAt = DateTime.UtcNow;
        _context.TaskItems.Update(taskItem);
        await _context.SaveChangesAsync();
        return taskItem;
    }

    public async Task DeleteAsync(Guid id)
    {
        var task = await _context.TaskItems.FindAsync(id);
        if (task is not null)
        {
            _context.TaskItems.Remove(task);
            await _context.SaveChangesAsync();
        }
    }
}
