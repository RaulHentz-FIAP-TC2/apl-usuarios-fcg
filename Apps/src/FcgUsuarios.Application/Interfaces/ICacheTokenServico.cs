namespace FcgUsuarios.Application.Interfaces;

/// <summary>
/// Abstração para o cache distribuído (Redis) de tokens JWT emitidos no login.
/// Chave utilizada: jwt:{email}.
/// </summary>
public interface ICacheTokenServico
{
    Task ArmazenarTokenAsync(string email, string token, TimeSpan tempoDeVida, CancellationToken cancellationToken = default);

    Task<string?> ObterTokenAsync(string email, CancellationToken cancellationToken = default);

    Task RemoverTokenAsync(string email, CancellationToken cancellationToken = default);
}
