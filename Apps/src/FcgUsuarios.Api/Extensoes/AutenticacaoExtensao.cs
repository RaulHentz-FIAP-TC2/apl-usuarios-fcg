using System.Text;
using FcgUsuarios.Infrastructure.Seguranca;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace FcgUsuarios.Api.Extensoes;

/// <summary>
/// Configura a autenticação via JWT Bearer, validando emissor, audiência,
/// tempo de vida e assinatura com a chave secreta compartilhada.
/// </summary>
public static class AutenticacaoExtensao
{
    public static IServiceCollection AdicionarAutenticacaoJwt(this IServiceCollection servicos, IConfiguration configuracao)
    {
        var configuracoesJwt = new ConfiguracoesJwt();
        configuracao.GetSection(ConfiguracoesJwt.Secao).Bind(configuracoesJwt);

        servicos
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opcoes =>
            {
                opcoes.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuracoesJwt.Emissor,
                    ValidAudience = configuracoesJwt.Audiencia,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuracoesJwt.ChaveSecreta)),
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });

        servicos.AddAuthorization();

        return servicos;
    }
}
