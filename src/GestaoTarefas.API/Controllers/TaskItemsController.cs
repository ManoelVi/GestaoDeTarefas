using GestaoTarefas.Application.DTOs.TaskItem;
using GestaoTarefas.Application.Interfaces;
using GestaoTarefas.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestaoTarefas.API.Controllers;

[ApiController]
[Route("api/projects/{projectId:guid}/tasks")]
[Authorize]
public class TaskItemsController : ControllerBase
{
    private readonly ITaskItemService _taskItemService;

    public TaskItemsController(ITaskItemService taskItemService)
    {
        _taskItemService = taskItemService;
    }

    [HttpGet]
    public async Task<ActionResult<List<TaskItemResponse>>> GetAll(
        Guid projectId, [FromQuery] TaskItemStatus? status)
    {
        var tasks = status.HasValue
            ? await _taskItemService.GetByStatusAsync(projectId, status.Value)
            : await _taskItemService.GetAllByProjectAsync(projectId);
        return Ok(tasks);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TaskItemResponse>> GetById(Guid id)
    {
        var task = await _taskItemService.GetByIdAsync(id);
        if (task is null) return NotFound();
        return Ok(task);
    }

    [HttpPost]
    public async Task<ActionResult<TaskItemResponse>> Create(
        Guid projectId, CreateTaskItemRequest request)
    {
        var task = await _taskItemService.CreateAsync(projectId, request);
        return CreatedAtAction(nameof(GetById), new { projectId, id = task.Id }, task);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TaskItemResponse>> Update(
        Guid id, UpdateTaskItemRequest request)
    {
        try
        {
            var task = await _taskItemService.UpdateAsync(id, request);
            return Ok(task);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _taskItemService.DeleteAsync(id);
        return NoContent();
    }
}
