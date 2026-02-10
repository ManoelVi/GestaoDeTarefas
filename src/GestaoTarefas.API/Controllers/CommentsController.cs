using System.Security.Claims;
using GestaoTarefas.Application.DTOs.Comment;
using GestaoTarefas.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestaoTarefas.API.Controllers;

[ApiController]
[Route("api/tasks/{taskItemId:guid}/comments")]
[Authorize]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;

    public CommentsController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<List<CommentResponse>>> GetAll(Guid taskItemId)
    {
        var comments = await _commentService.GetAllByTaskItemAsync(taskItemId);
        return Ok(comments);
    }

    [HttpPost]
    public async Task<ActionResult<CommentResponse>> Create(
        Guid taskItemId, CreateCommentRequest request)
    {
        var comment = await _commentService.CreateAsync(taskItemId, GetUserId(), request);
        return Created(string.Empty, comment);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _commentService.DeleteAsync(id);
        return NoContent();
    }
}
