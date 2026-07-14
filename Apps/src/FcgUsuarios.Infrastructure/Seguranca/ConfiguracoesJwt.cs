namespace FcgUsuarios.Infrastructure.Seguranca;

/// <summary>
/// Configurações do token JWT, ligadas via appsettings/ConfigMap+Secret.
/// </summary>
public sealed class ConfiguracoesJwt
{
    public const string Secao = "Jwt";

    public string ChaveSecreta { get; set; } = string.Empty;

    public string Emissor { get; set; } = "apl-usuarios-fcg";

    public string Audiencia { get; set; } = "fcg-microsservicos";

    public int MinutosExpiracao { get; set; } = 60;
}
