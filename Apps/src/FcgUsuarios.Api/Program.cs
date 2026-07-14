using FcgUsuarios.Api.Extensoes;
using FcgUsuarios.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AdicionarServicosDaAplicacao(builder.Configuration);
builder.Services.AdicionarAutenticacaoJwt(builder.Configuration);
builder.Services.AdicionarSwaggerComBearer();
builder.Services.AdicionarVerificacoesDeSaude(builder.Configuration);

var app = builder.Build();

// Swagger habilitado em todos os ambientes para facilitar a validação da entrega
// (inclusive quando implantado no Kubernetes com ASPNETCORE_ENVIRONMENT=Production).
app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<TratamentoExcecoesMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapHealthChecks("/health/live", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = _ => false
});

app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = verificacao => verificacao.Tags.Contains("ready")
});

app.Run();

/// <summary>
/// Classe parcial pública exposta para permitir testes de integração via
/// WebApplicationFactory.
/// </summary>
public partial class Program
{
}
