using FcgUsuarios.Domain.Entidades;

namespace FcgUsuarios.Domain.Interfaces;

/// <summary>
/// Contrato de persistência do agregado Usuario. A implementação concreta
/// reside na camada de Infraestrutura (MongoDB).
/// </summary>
public interface IUsuarioRepositorio
{
    Task<Usuario?> ObterPorIdAsync(string id, CancellationToken cancellationToken = default);

    Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<Usuario>> ObterTodosAsync(CancellationToken cancellationToken = default);

    Task AdicionarAsync(Usuario usuario, CancellationToken cancellationToken = default);

    Task AtualizarAsync(Usuario usuario, CancellationToken cancellationToken = default);

    Task RemoverAsync(string id, CancellationToken cancellationToken = default);
}
