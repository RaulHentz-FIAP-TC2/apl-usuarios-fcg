using FcgUsuarios.Application.Interfaces;
using FcgUsuarios.Domain.Eventos;
using MassTransit;

namespace FcgUsuarios.Infrastructure.Mensageria.Publicadores;

/// <summary>
/// Publica os eventos de integração do domínio de usuários no RabbitMQ,
/// utilizando o barramento configurado pelo MassTransit.
/// </summary>
public sealed class UsuarioEventoPublicador : IPublicadorEventos
{
    private readonly IPublishEndpoint _publishEndpoint;

    public UsuarioEventoPublicador(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    public Task PublicarUsuarioCriadoAsync(UsuarioCriadoEvento evento, CancellationToken cancellationToken = default) =>
        _publishEndpoint.Publish(evento, cancellationToken);
}
