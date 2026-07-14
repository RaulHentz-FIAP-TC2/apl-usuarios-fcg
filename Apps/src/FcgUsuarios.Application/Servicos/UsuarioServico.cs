using FcgUsuarios.Application.DTOs;
using FcgUsuarios.Application.Interfaces;
using FcgUsuarios.Domain.Entidades;
using FcgUsuarios.Domain.Enums;
using FcgUsuarios.Domain.Eventos;
using FcgUsuarios.Domain.Excecoes;
using FcgUsuarios.Domain.Interfaces;
using FcgUsuarios.Domain.ObjetosDeValor;

namespace FcgUsuarios.Application.Servicos;

/// <summary>
/// Orquestra os casos de uso de CRUD de usuário: valida regras de domínio,
/// persiste via repositório e publica o evento de integração ao final de
/// cada operação, conforme fluxo definido para o apl-usuarios-fcg.
/// </summary>
public sealed class UsuarioServico : IUsuarioServico
{
    private readonly IUsuarioRepositorio _usuarioRepositorio;
    private readonly IServicoHashSenha _servicoHashSenha;
    private readonly IPublicadorEventos _publicadorEventos;

    public UsuarioServico(
        IUsuarioRepositorio usuarioRepositorio,
        IServicoHashSenha servicoHashSenha,
        IPublicadorEventos publicadorEventos)
    {
        _usuarioRepositorio = usuarioRepositorio;
        _servicoHashSenha = servicoHashSenha;
        _publicadorEventos = publicadorEventos;
    }

    public Task<UsuarioResponse> RegistrarAsync(CriarUsuarioRequest requisicao, CancellationToken cancellationToken = default) =>
        // Auto-cadastro público: força o tipo Comum, independentemente do que veio na
        // requisição, para que um visitante anônimo não consiga se cadastrar como Administrador.
        CriarAsync(requisicao with { Tipo = TipoUsuario.Comum }, cancellationToken);

    public async Task<UsuarioResponse> CriarAsync(CriarUsuarioRequest requisicao, CancellationToken cancellationToken = default)
    {
        var email = Email.Criar(requisicao.Email);

        var usuarioExistente = await _usuarioRepositorio.ObterPorEmailAsync(email.Endereco, cancellationToken);
        if (usuarioExistente is not null)
        {
            throw new DominioExcecao("Já existe um usuário cadastrado com este e-mail.");
        }

        var senha = Senha.Criar(requisicao.Senha);
        var senhaHash = _servicoHashSenha.GerarHash(senha.Valor);

        var usuario = Usuario.Criar(requisicao.Nome, email, senhaHash, requisicao.Tipo);

        await _usuarioRepositorio.AdicionarAsync(usuario, cancellationToken);

        // UsuarioCriadoEvento é publicado apenas na criação (conforme fluxo definido no
        // Detalhes_fluxo_projeto.md: apl-usuarios-fcg publica o evento só ao criar um usuário,
        // e apl-notificacoes-fcg o consome para enviar o e-mail de boas-vindas). Atualização e
        // remoção não publicam este evento — não haveria notificação semanticamente
        // correspondente a "boas-vindas" nesses casos.
        await PublicarEventoDeCriacaoAsync(usuario, cancellationToken);

        return MapearParaResponse(usuario);
    }

    public async Task<UsuarioResponse> AtualizarAsync(string id, AtualizarUsuarioRequest requisicao, CancellationToken cancellationToken = default)
    {
        var usuario = await ObterUsuarioOuFalharAsync(id, cancellationToken);

        if (!string.IsNullOrWhiteSpace(requisicao.Nome))
        {
            usuario.AtualizarNome(requisicao.Nome);
        }

        if (!string.IsNullOrWhiteSpace(requisicao.Email))
        {
            usuario.AtualizarEmail(Email.Criar(requisicao.Email));
        }

        if (!string.IsNullOrWhiteSpace(requisicao.Senha))
        {
            var senha = Senha.Criar(requisicao.Senha);
            usuario.AtualizarSenhaHash(_servicoHashSenha.GerarHash(senha.Valor));
        }

        await _usuarioRepositorio.AtualizarAsync(usuario, cancellationToken);

        return MapearParaResponse(usuario);
    }

    public async Task<IReadOnlyCollection<UsuarioResponse>> ObterTodosAsync(CancellationToken cancellationToken = default)
    {
        var usuarios = await _usuarioRepositorio.ObterTodosAsync(cancellationToken);
        return usuarios.Select(MapearParaResponse).ToList();
    }

    public async Task<UsuarioResponse> ObterPorIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var usuario = await ObterUsuarioOuFalharAsync(id, cancellationToken);
        return MapearParaResponse(usuario);
    }

    public async Task RemoverAsync(string id, CancellationToken cancellationToken = default)
    {
        await ObterUsuarioOuFalharAsync(id, cancellationToken);

        await _usuarioRepositorio.RemoverAsync(id, cancellationToken);
    }

    private async Task<Usuario> ObterUsuarioOuFalharAsync(string id, CancellationToken cancellationToken)
    {
        var usuario = await _usuarioRepositorio.ObterPorIdAsync(id, cancellationToken);
        if (usuario is null)
        {
            throw new DominioExcecao($"Usuário com id '{id}' não encontrado.");
        }

        return usuario;
    }

    private Task PublicarEventoDeCriacaoAsync(Usuario usuario, CancellationToken cancellationToken)
    {
        var evento = new UsuarioCriadoEvento(
            Guid.NewGuid(),
            DateTime.UtcNow,
            usuario.Id,
            usuario.Nome,
            usuario.Email.Endereco,
            usuario.Tipo.ToString(),
            "BoasVindas");

        return _publicadorEventos.PublicarUsuarioCriadoAsync(evento, cancellationToken);
    }

    private static UsuarioResponse MapearParaResponse(Usuario usuario) =>
        new(usuario.Id, usuario.Nome, usuario.Email.Endereco, usuario.Tipo, usuario.CriadoEm);
}
