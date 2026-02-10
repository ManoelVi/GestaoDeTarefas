namespace GestaoTarefas.Application.DTOs.Comment;

public class CommentResponse
{
    public Guid Id { get; set; }
    public string Conteudo { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public string UserNome { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
