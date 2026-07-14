namespace FcgUsuarios.Infrastructure.Cache;

/// <summary>
/// Configurações de conexão ao Redis, ligadas via appsettings/ConfigMap+Secret.
/// </summary>
public sealed class ConfiguracoesRedis
{
    public const string Secao = "Redis";

    // Nome alinhado ao contrato de runtime real (fcg-infra/docker-compose.yml define
    // "Redis__StringConexao"), e não "ConnectionString" — mesmo padrão usado em
    // apl-catalogo-jogos-fcg.
    public string StringConexao { get; set; } = string.Empty;
}
