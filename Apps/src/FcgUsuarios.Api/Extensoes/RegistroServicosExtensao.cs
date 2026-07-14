using FcgUsuarios.Application.Interfaces;
using FcgUsuarios.Application.Servicos;
using FcgUsuarios.Infrastructure;
using FcgUsuarios.Infrastructure.Persistencia;
using Microsoft.OpenApi.Models;

namespace FcgUsuarios.Api.Extensoes;

/// <summary>
/// Centraliza o registro de serviços da aplicação (casos de uso, infraestrutura,
/// Swagger e health checks), mantendo o Program.cs enxuto.
/// </summary>
public static class RegistroServicosExtensao
{
    public static IServiceCollection AdicionarServicosDaAplicacao(this IServiceCollection servicos, IConfiguration configuracao)
    {
        servicos.AddScoped<IUsuarioServico, UsuarioServico>();
        servicos.AddScoped<IAutenticacaoServico, AutenticacaoServico>();

        servicos.AdicionarInfraestrutura(configuracao);

        return servicos;
    }

    public static IServiceCollection AdicionarSwaggerComBearer(this IServiceCollection servicos)
    {
        servicos.AddEndpointsApiExplorer();
        servicos.AddSwaggerGen(configuracaoSwagger =>
        {
            configuracaoSwagger.SwaggerDoc("v1", new OpenApiInfo { Title = "FCG Usuários API", Version = "v1" });

            configuracaoSwagger.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Informe o token JWT no formato: Bearer {token}"
            });

            configuracaoSwagger.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                    },
                    Array.Empty<string>()
                }
            });
        });

        return servicos;
    }

    public static IServiceCollection AdicionarVerificacoesDeSaude(this IServiceCollection servicos, IConfiguration configuracao)
    {
        var stringConexaoMongo = configuracao.GetSection(ConfiguracoesMongoDb.Secao)["ConnectionString"] ?? "mongodb://localhost:27017";
        var stringConexaoRedis = configuracao.GetSection("Redis")["StringConexao"] ?? "localhost:6379";

        servicos.AddHealthChecks()
            .AddMongoDb(stringConexaoMongo, name: "mongodb", tags: new[] { "ready" })
            .AddRedis(stringConexaoRedis, name: "redis", tags: new[] { "ready" });

        return servicos;
    }
}
