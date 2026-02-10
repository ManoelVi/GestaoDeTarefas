namespace GestaoTarefas.Application.DTOs.Project;

public class ProjectResponse
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int TotalTasks { get; set; }
}
