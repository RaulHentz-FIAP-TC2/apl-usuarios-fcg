using FcgUsuarios.Application.DTOs;

namespace FcgUsuarios.Application.Interfaces;

/// <summary>
/// Casos de uso relacionados ao CRUD de usuários.
/// </summary>
public interface IUsuarioServico
{
    Task<UsuarioResponse> CriarAsync(CriarUsuarioRequest requisicao, CancellationToken cancellationToken = default);

    /// <summary>
    /// Auto-cadastro público (endpoint anônimo): sempre cria o usuário com o
    /// tipo <see cref="Domain.Enums.TipoUsuario.Comum"/>, ignorando qualquer
    /// valor de <c>Tipo</c> enviado na requisição, para impedir que um
    /// visitante anônimo se auto-promova a Administrador.
    /// </summary>
    Task<UsuarioResponse> RegistrarAsync(CriarUsuarioRequest requisicao, CancellationToken cancellationToken = default);

    Task<UsuarioResponse> AtualizarAsync(string id, AtualizarUsuarioRequest requisicao, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<UsuarioResponse>> ObterTodosAsync(CancellationToken cancellationToken = default);

    Task<UsuarioResponse> ObterPorIdAsync(string id, CancellationToken cancellationToken = default);

    Task RemoverAsync(string id, CancellationToken cancellationToken = default);
}
