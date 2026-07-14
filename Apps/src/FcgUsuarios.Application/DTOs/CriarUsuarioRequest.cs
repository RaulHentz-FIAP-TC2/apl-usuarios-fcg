using FcgUsuarios.Domain.Enums;

namespace FcgUsuarios.Application.DTOs;

/// <summary>
/// Dados de entrada para criação de um novo usuário.
/// </summary>
public sealed record CriarUsuarioRequest(string Nome, string Email, string Senha, TipoUsuario Tipo);
