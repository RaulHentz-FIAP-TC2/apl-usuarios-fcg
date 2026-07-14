using FcgUsuarios.Domain.Enums;

namespace FcgUsuarios.Application.DTOs;

/// <summary>
/// Representação de um usuário exposta pela API. Nunca expõe a senha/hash.
/// </summary>
public sealed record UsuarioResponse(string Id, string Nome, string Email, TipoUsuario Tipo, DateTime CriadoEm);
