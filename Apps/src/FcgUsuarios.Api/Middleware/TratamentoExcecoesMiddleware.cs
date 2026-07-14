using System.Net;
using FcgUsuarios.Domain.Excecoes;
using Microsoft.AspNetCore.Mvc;

namespace FcgUsuarios.Api.Middleware;

/// <summary>
/// Middleware global de tratamento de exceções, convertendo falhas de
/// domínio e erros inesperados em respostas padronizadas (Problem Details).
/// </summary>
public sealed class TratamentoExcecoesMiddleware
{
    private readonly RequestDelegate _proximo;
    private readonly ILogger<TratamentoExcecoesMiddleware> _logger;

    public TratamentoExcecoesMiddleware(RequestDelegate proximo, ILogger<TratamentoExcecoesMiddleware> logger)
    {
        _proximo = proximo;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await _proximo(contexto);
        }
        catch (DominioExcecao excecaoDominio)
        {
            await EscreverProblemaAsync(contexto, HttpStatusCode.BadRequest, "Requisição inválida", excecaoDominio.Message);
        }
        catch (Exception excecaoNaoTratada)
        {
            _logger.LogError(excecaoNaoTratada, "Erro não tratado ao processar a requisição {Caminho}", contexto.Request.Path);
            await EscreverProblemaAsync(contexto, HttpStatusCode.InternalServerError, "Erro interno", "Ocorreu um erro inesperado ao processar a requisição.");
        }
    }

    private static async Task EscreverProblemaAsync(HttpContext contexto, HttpStatusCode statusCode, string titulo, string detalhe)
    {
        var problemDetails = new ProblemDetails
        {
            Status = (int)statusCode,
            Title = titulo,
            Detail = detalhe,
            Instance = contexto.Request.Path
        };

        contexto.Response.ContentType = "application/problem+json";
        contexto.Response.StatusCode = (int)statusCode;

        await contexto.Response.WriteAsJsonAsync(problemDetails);
    }
}
