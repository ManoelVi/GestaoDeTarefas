using GestaoTarefas.Application.DTOs.Auth;

namespace GestaoTarefas.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
}
