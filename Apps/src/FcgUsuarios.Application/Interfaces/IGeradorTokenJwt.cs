using FcgUsuarios.Domain.Entidades;

namespace FcgUsuarios.Application.Interfaces;

/// <summary>
/// Abstração para geração do token JWT a partir dos dados do usuário autenticado.
/// </summary>
public interface IGeradorTokenJwt
{
    (string Token, DateTime ExpiraEm) Gerar(Usuario usuario);
}
