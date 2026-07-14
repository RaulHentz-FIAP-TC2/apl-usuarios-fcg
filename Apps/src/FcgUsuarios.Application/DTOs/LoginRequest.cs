namespace FcgUsuarios.Application.DTOs;

/// <summary>
/// Dados de entrada para autenticação do usuário.
/// </summary>
public sealed record LoginRequest(string Email, string Senha);
