namespace FcgUsuarios.Infrastructure.Mensageria;

/// <summary>
/// Configurações de conexão ao RabbitMQ, ligadas via appsettings/ConfigMap+Secret.
/// Nomes de propriedade ("Port"/"Usuario") alinhados ao contrato de runtime real
/// definido em fcg-infra/docker-compose.yml (RabbitMQ__Port, RabbitMQ__Usuario) e ao
/// mesmo padrão usado em apl-catalogo-jogos-fcg.
/// </summary>
public sealed class ConfiguracoesRabbitMq
{
    public const string Secao = "RabbitMQ";

    public string Host { get; set; } = "localhost";

    public ushort Port { get; set; } = 5672;

    public string Usuario { get; set; } = "guest";

    public string Senha { get; set; } = "guest";
}
