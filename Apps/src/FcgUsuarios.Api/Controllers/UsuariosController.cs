using FcgUsuarios.Application.DTOs;
using FcgUsuarios.Application.Interfaces;
using FcgUsuarios.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FcgUsuarios.Api.Controllers;

/// <summary>
/// Endpoints de CRUD de usuário. O auto-cadastro público fica isolado em
/// POST /api/usuarios/registro (sempre cria usuário Comum); a criação via
/// POST /api/usuarios exige perfil Administrador (único caminho para criar
/// outro Administrador). As demais operações exigem autenticação, e a
/// remoção exige perfil Administrador.
/// </summary>
[ApiController]
[Route("api/usuarios")]
public sealed class UsuariosController : ControllerBase
{
    private readonly IUsuarioServico _usuarioServico;

    public UsuariosController(IUsuarioServico usuarioServico)
    {
        _usuarioServico = usuarioServico;
    }

    [HttpPost("registro")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Registrar([FromBody] CriarUsuarioRequest requisicao, CancellationToken cancellationToken)
    {
        var usuarioCriado = await _usuarioServico.RegistrarAsync(requisicao, cancellationToken);
        return CreatedAtAction(nameof(ObterPorId), new { id = usuarioCriado.Id }, usuarioCriado);
    }

    [HttpPost]
    [Authorize(Roles = nameof(TipoUsuario.Administrador))]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Criar([FromBody] CriarUsuarioRequest requisicao, CancellationToken cancellationToken)
    {
        var usuarioCriado = await _usuarioServico.CriarAsync(requisicao, cancellationToken);
        return CreatedAtAction(nameof(ObterPorId), new { id = usuarioCriado.Id }, usuarioCriado);
    }

    [HttpPut("{id}")]
    [Authorize]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Atualizar(string id, [FromBody] AtualizarUsuarioRequest requisicao, CancellationToken cancellationToken)
    {
        var usuarioAtualizado = await _usuarioServico.AtualizarAsync(id, requisicao, cancellationToken);
        return Ok(usuarioAtualizado);
    }

    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(IReadOnlyCollection<UsuarioResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterTodos(CancellationToken cancellationToken)
    {
        var usuarios = await _usuarioServico.ObterTodosAsync(cancellationToken);
        return Ok(usuarios);
    }

    [HttpGet("{id}")]
    [Authorize]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterPorId(string id, CancellationToken cancellationToken)
    {
        var usuario = await _usuarioServico.ObterPorIdAsync(id, cancellationToken);
        return Ok(usuario);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = nameof(TipoUsuario.Administrador))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Remover(string id, CancellationToken cancellationToken)
    {
        await _usuarioServico.RemoverAsync(id, cancellationToken);
        return NoContent();
    }
}
