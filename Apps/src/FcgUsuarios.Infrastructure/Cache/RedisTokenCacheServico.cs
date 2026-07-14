using FcgUsuarios.Application.Interfaces;
using StackExchange.Redis;

namespace FcgUsuarios.Infrastructure.Cache;

/// <summary>
/// Armazena o token JWT emitido no login em cache distribuído Redis, sob a
/// chave "jwt:{email}", respeitando o TTL de expiração do token.
/// </summary>
public sealed class RedisTokenCacheServico : ICacheTokenServico
{
    private readonly IConnectionMultiplexer _conexao;

    public RedisTokenCacheServico(IConnectionMultiplexer conexao)
    {
        _conexao = conexao;
    }

    public Task ArmazenarTokenAsync(string email, string token, TimeSpan tempoDeVida, CancellationToken cancellationToken = default)
    {
        var bancoDados = _conexao.GetDatabase();
        return bancoDados.StringSetAsync(ChaveDoToken(email), token, tempoDeVida);
    }

    public async Task<string?> ObterTokenAsync(string email, CancellationToken cancellationToken = default)
    {
        var bancoDados = _conexao.GetDatabase();
        var valor = await bancoDados.StringGetAsync(ChaveDoToken(email));
        return valor.HasValue ? valor.ToString() : null;
    }

    public Task RemoverTokenAsync(string email, CancellationToken cancellationToken = default)
    {
        var bancoDados = _conexao.GetDatabase();
        return bancoDados.KeyDeleteAsync(ChaveDoToken(email));
    }

    private static string ChaveDoToken(string email) => $"jwt:{email}";
}
