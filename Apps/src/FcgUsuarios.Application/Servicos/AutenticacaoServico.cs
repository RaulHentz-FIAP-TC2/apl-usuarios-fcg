using FcgUsuarios.Application.DTOs;
using FcgUsuarios.Application.Interfaces;
using FcgUsuarios.Domain.Excecoes;
using FcgUsuarios.Domain.Interfaces;

namespace FcgUsuarios.Application.Servicos;

/// <summary>
/// Valida as credenciais do usuário, gera o token JWT e o armazena no Redis
/// (chave jwt:{email}), conforme fluxo de autenticação definido para o
/// apl-usuarios-fcg.
/// </summary>
public sealed class AutenticacaoServico : IAutenticacaoServico
{
    private readonly IUsuarioRepositorio _usuarioRepositorio;
    private readonly IServicoHashSenha _servicoHashSenha;
    private readonly IGeradorTokenJwt _geradorTokenJwt;
    private readonly ICacheTokenServico _cacheTokenServico;

    public AutenticacaoServico(
        IUsuarioRepositorio usuarioRepositorio,
        IServicoHashSenha servicoHashSenha,
        IGeradorTokenJwt geradorTokenJwt,
        ICacheTokenServico cacheTokenServico)
    {
        _usuarioRepositorio = usuarioRepositorio;
        _servicoHashSenha = servicoHashSenha;
        _geradorTokenJwt = geradorTokenJwt;
        _cacheTokenServico = cacheTokenServico;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest requisicao, CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepositorio.ObterPorEmailAsync(requisicao.Email, cancellationToken);
        if (usuario is null || !_servicoHashSenha.Verificar(requisicao.Senha, usuario.SenhaHash))
        {
            throw new DominioExcecao("E-mail ou senha inválidos.");
        }

        var (token, expiraEm) = _geradorTokenJwt.Gerar(usuario);

        var tempoDeVida = expiraEm - DateTime.UtcNow;
        await _cacheTokenServico.ArmazenarTokenAsync(usuario.Email.Endereco, token, tempoDeVida, cancellationToken);

        return new LoginResponse(token, expiraEm);
    }
}
