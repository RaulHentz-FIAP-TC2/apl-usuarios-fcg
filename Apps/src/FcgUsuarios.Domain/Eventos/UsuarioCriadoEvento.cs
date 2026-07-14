using MassTransit;

namespace FcgUsuarios.Domain.Eventos;

[MessageUrn("fcg:UsuarioCriadoEvento")]
public sealed record UsuarioCriadoEvento(
    Guid EventoId,
    DateTime OcorridoEm,
    string UsuarioId,
    string NomeUsuario,
    string EmailUsuario,
    string TipoUsuario,
    string TipoNotificacao);
