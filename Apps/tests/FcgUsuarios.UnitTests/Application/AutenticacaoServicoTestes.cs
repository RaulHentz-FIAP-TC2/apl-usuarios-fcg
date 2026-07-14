using FcgUsuarios.Application.DTOs;
using FcgUsuarios.Application.Interfaces;
using FcgUsuarios.Application.Servicos;
using FcgUsuarios.Domain.Entidades;
using FcgUsuarios.Domain.Enums;
using FcgUsuarios.Domain.Excecoes;
using FcgUsuarios.Domain.Interfaces;
using FcgUsuarios.Domain.ObjetosDeValor;
using FluentAssertions;
using Moq;
using Xunit;

namespace FcgUsuarios.UnitTests.Application;

public class AutenticacaoServicoTestes
{
    private readonly Mock<IUsuarioRepositorio> _usuarioRepositorioMock = new();
    private readonly Mock<IServicoHashSenha> _servicoHashSenhaMock = new();
    private readonly Mock<IGeradorTokenJwt> _geradorTokenJwtMock = new();
    private readonly Mock<ICacheTokenServico> _cacheTokenServicoMock = new();
    private readonly AutenticacaoServico _autenticacaoServico;

    public AutenticacaoServicoTestes()
    {
        _autenticacaoServico = new AutenticacaoServico(
            _usuarioRepositorioMock.Object,
            _servicoHashSenhaMock.Object,
            _geradorTokenJwtMock.Object,
            _cacheTokenServicoMock.Object);
    }

    [Fact]
    public async Task LoginAsync_ComCredenciaisValidas_DeveRetornarTokenEArmazenarNoCache()
    {
        var usuario = Usuario.Criar("Joana", Email.Criar("joana@teste.com"), "hash-armazenado", TipoUsuario.Comum);
        usuario.DefinirId("id-1");

        var expiraEm = DateTime.UtcNow.AddMinutes(60);

        _usuarioRepositorioMock
            .Setup(repositorio => repositorio.ObterPorEmailAsync("joana@teste.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(usuario);

        _servicoHashSenhaMock
            .Setup(servico => servico.Verificar("Senha@123", "hash-armazenado"))
            .Returns(true);

        _geradorTokenJwtMock
            .Setup(gerador => gerador.Gerar(usuario))
            .Returns(("token-gerado", expiraEm));

        var resposta = await _autenticacaoServico.LoginAsync(new LoginRequest("joana@teste.com", "Senha@123"));

        resposta.Token.Should().Be("token-gerado");
        resposta.ExpiraEm.Should().Be(expiraEm);

        _cacheTokenServicoMock.Verify(
            cache => cache.ArmazenarTokenAsync("joana@teste.com", "token-gerado", It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task LoginAsync_ComUsuarioInexistente_DeveLancarDominioExcecao()
    {
        _usuarioRepositorioMock
            .Setup(repositorio => repositorio.ObterPorEmailAsync("inexistente@teste.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync((Usuario?)null);

        var acao = () => _autenticacaoServico.LoginAsync(new LoginRequest("inexistente@teste.com", "Senha@123"));

        await acao.Should().ThrowAsync<DominioExcecao>();
    }

    [Fact]
    public async Task LoginAsync_ComSenhaIncorreta_DeveLancarDominioExcecao()
    {
        var usuario = Usuario.Criar("Joana", Email.Criar("joana@teste.com"), "hash-armazenado", TipoUsuario.Comum);

        _usuarioRepositorioMock
            .Setup(repositorio => repositorio.ObterPorEmailAsync("joana@teste.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(usuario);

        _servicoHashSenhaMock
            .Setup(servico => servico.Verificar("SenhaErrada@1", "hash-armazenado"))
            .Returns(false);

        var acao = () => _autenticacaoServico.LoginAsync(new LoginRequest("joana@teste.com", "SenhaErrada@1"));

        await acao.Should().ThrowAsync<DominioExcecao>();
    }
}
