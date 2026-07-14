using FcgUsuarios.Application.DTOs;
using FcgUsuarios.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FcgUsuarios.Api.Controllers;

/// <summary>
/// Endpoint responsável pela autenticação do usuário e emissão do token JWT.
/// </summary>
[ApiController]
[Route("api/autenticacao")]
public sealed class AutenticacaoController : ControllerBase
{
    private readonly IAutenticacaoServico _autenticacaoServico;

    public AutenticacaoController(IAutenticacaoServico autenticacaoServico)
    {
        _autenticacaoServico = autenticacaoServico;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Login([FromBody] LoginRequest requisicao, CancellationToken cancellationToken)
    {
        var resposta = await _autenticacaoServico.LoginAsync(requisicao, cancellationToken);
        return Ok(resposta);
    }
}
