namespace FcgUsuarios.Infrastructure.Persistencia;

/// <summary>
/// Configurações de conexão ao MongoDB, ligadas via appsettings/ConfigMap+Secret.
/// </summary>
public sealed class ConfiguracoesMongoDb
{
    public const string Secao = "MongoDb";

    public string ConnectionString { get; set; } = string.Empty;

    public string NomeBancoDados { get; set; } = "fcg-usuarios-db";
}
