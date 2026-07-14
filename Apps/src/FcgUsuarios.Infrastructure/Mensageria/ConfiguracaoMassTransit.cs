using FcgUsuarios.Domain.Eventos;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FcgUsuarios.Infrastructure.Mensageria;

/// <summary>
/// Extension method responsável por registrar o MassTransit com o transporte
/// RabbitMQ, isolando o Program.cs dos detalhes de configuração do barramento.
/// </summary>
public static class ConfiguracaoMassTransit
{
    public static IServiceCollection AdicionarMassTransitRabbitMq(this IServiceCollection servicos, IConfiguration configuracao)
    {
        var configuracoesRabbitMq = new ConfiguracoesRabbitMq();
        configuracao.GetSection(ConfiguracoesRabbitMq.Secao).Bind(configuracoesRabbitMq);

        servicos.AddMassTransit(configuradorBarramento =>
        {
            configuradorBarramento.UsingRabbitMq((contexto, configuradorRabbitMq) =>
            {
                configuradorRabbitMq.Host(configuracoesRabbitMq.Host, configuracoesRabbitMq.Port, "/", configuradorHost =>
                {
                    configuradorHost.Username(configuracoesRabbitMq.Usuario);
                    configuradorHost.Password(configuracoesRabbitMq.Senha);
                });

                // Nome de exchange canônico ("user-created-event"), IGUAL em todos os serviços que
                // publicam/consomem este evento (aqui: publisher; consumido pelo apl-notificacoes-fcg).
                // Necessário pois o MassTransit usa por padrão o namespace CLR completo do tipo da
                // mensagem para nomear a exchange, o que quebraria o roteamento entre serviços com
                // namespaces distintos (FcgUsuarios.* vs FcgNotificacoes.*).
                configuradorRabbitMq.Message<UsuarioCriadoEvento>(x => x.SetEntityName("user-created-event"));

                configuradorRabbitMq.ConfigureEndpoints(contexto);
            });
        });

        return servicos;
    }
}
