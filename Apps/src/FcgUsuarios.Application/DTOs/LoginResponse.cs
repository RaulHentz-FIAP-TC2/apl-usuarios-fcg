namespace FcgUsuarios.Application.DTOs;

/// <summary>
/// Resposta do processo de autenticação, contendo o token JWT gerado.
/// </summary>
public sealed record LoginResponse(string Token, DateTime ExpiraEm);
