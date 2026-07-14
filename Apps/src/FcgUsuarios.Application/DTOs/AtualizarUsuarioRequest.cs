namespace FcgUsuarios.Application.DTOs;

/// <summary>
/// Dados de entrada para atualização de um usuário existente.
/// Todos os campos são opcionais: apenas os informados serão alterados.
/// </summary>
public sealed record AtualizarUsuarioRequest(string? Nome, string? Email, string? Senha);
