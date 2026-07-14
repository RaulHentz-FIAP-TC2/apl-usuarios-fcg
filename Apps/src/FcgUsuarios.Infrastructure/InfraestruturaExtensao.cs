using FcgUsuarios.Application.Interfaces;
using FcgUsuarios.Domain.Interfaces;
using FcgUsuarios.Infrastructure.Cache;
using FcgUsuarios.Infrastructure.Mensageria;
using FcgUsuarios.Infrastructure.Mensageria.Publicadores;
using FcgUsuarios.Infrastructure.Persistencia;
using FcgUsuarios.Infrastructure.Persistencia.Mapeamentos;
using FcgUsuarios.Infrastructure.Persistencia.Repositorios;
using FcgUsuarios.Infrastructure.Seguranca;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace FcgUsuarios.Infrastructure;

/// <summary>
/// Ponto único de registro de todos os serviços de infraestrutura
/// (persistência, cache, mensageria e segurança) no container de DI.
/// </summary>
public static class InfraestruturaExtensao
{
    public static IServiceCollection AdicionarInfraestrutura(this IServiceCollection servicos, IConfiguration configuracao)
    {
        UsuarioMap.Registrar();

        servicos.Configure<ConfiguracoesMongoDb>(configuracao.GetSection(ConfiguracoesMongoDb.Secao));
        servicos.Configure<ConfiguracoesJwt>(configuracao.GetSection(ConfiguracoesJwt.Secao));

        servicos.AddSingleton<MongoDbContexto>();
        servicos.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();

        var stringConexaoRedis = configuracao.GetSection(ConfiguracoesRedis.Secao)["StringConexao"] ?? "localhost:6379";
        servicos.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(stringConexaoRedis));
        servicos.AddScoped<ICacheTokenServico, RedisTokenCacheServico>();

        servicos.AddScoped<IServicoHashSenha, HashSenha>();
        servicos.AddScoped<IGeradorTokenJwt, GeradorTokenJwt>();
        servicos.AddScoped<IPublicadorEventos, UsuarioEventoPublicador>();

        servicos.AdicionarMassTransitRabbitMq(configuracao);

        return servicos;
    }
}
