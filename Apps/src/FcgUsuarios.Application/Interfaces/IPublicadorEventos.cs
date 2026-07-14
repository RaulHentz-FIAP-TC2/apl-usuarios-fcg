using FcgUsuarios.Domain.Eventos;

namespace FcgUsuarios.Application.Interfaces;

/// <summary>
/// Abstração para publicação de eventos de integração no barramento de
/// mensageria (RabbitMQ via MassTransit, implementado na Infraestrutura).
/// </summary>
public interface IPublicadorEventos
{
    Task PublicarUsuarioCriadoAsync(UsuarioCriadoEvento evento, CancellationToken cancellationToken = default);
}
