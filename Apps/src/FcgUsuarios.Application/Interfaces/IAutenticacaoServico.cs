using FcgUsuarios.Application.DTOs;

namespace FcgUsuarios.Application.Interfaces;

/// <summary>
/// Caso de uso de autenticação de usuários via login/senha.
/// </summary>
public interface IAutenticacaoServico
{
    Task<LoginResponse> LoginAsync(LoginRequest requisicao, CancellationToken cancellationToken = default);
}
