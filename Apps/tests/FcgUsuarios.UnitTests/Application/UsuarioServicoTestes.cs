using FcgUsuarios.Application.DTOs;
using FcgUsuarios.Application.Interfaces;
using FcgUsuarios.Application.Servicos;
using FcgUsuarios.Domain.Entidades;
using FcgUsuarios.Domain.Enums;
using FcgUsuarios.Domain.Eventos;
using FcgUsuarios.Domain.Excecoes;
using FcgUsuarios.Domain.Interfaces;
using FcgUsuarios.Domain.ObjetosDeValor;
using FluentAssertions;
using Moq;
using Xunit;

namespace FcgUsuarios.UnitTests.Application;

public class UsuarioServicoTestes
{
    private readonly Mock<IUsuarioRepositorio> _usuarioRepositorioMock = new();
    private readonly Mock<IServicoHashSenha> _servicoHashSenhaMock = new();
    private readonly Mock<IPublicadorEventos> _publicadorEventosMock = new();
    private readonly UsuarioServico _usuarioServico;

    public UsuarioServicoTestes()
    {
        _usuarioServico = new UsuarioServico(
            _usuarioRepositorioMock.Object,
            _servicoHashSenhaMock.Object,
            _publicadorEventosMock.Object);
    }

    [Fact]
    public async Task CriarAsync_ComEmailNaoCadastrado_DeveCriarUsuarioEPublicarEvento()
    {
        var requisicao = new CriarUsuarioRequest("Joana", "joana@teste.com", "Senha@123", TipoUsuario.Comum);

        _usuarioRepositorioMock
            .Setup(repositorio => repositorio.ObterPorEmailAsync("joana@teste.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync((Usuario?)null);

        _servicoHashSenhaMock
            .Setup(servico => servico.GerarHash("Senha@123"))
            .Returns("hash-gerado");

        _usuarioRepositorioMock
            .Setup(repositorio => repositorio.AdicionarAsync(It.IsAny<Usuario>(), It.IsAny<CancellationToken>()))
            .Callback<Usuario, CancellationToken>((usuario, _) => usuario.DefinirId("id-1"))
            .Returns(Task.CompletedTask);

        var resposta = await _usuarioServico.CriarAsync(requisicao);

        resposta.Id.Should().Be("id-1");
        resposta.Nome.Should().Be("Joana");
        resposta.Email.Should().Be("joana@teste.com");

        _publicadorEventosMock.Verify(
            publicador => publicador.PublicarUsuarioCriadoAsync(It.IsAny<UsuarioCriadoEvento>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CriarAsync_ComEmailJaCadastrado_DeveLancarDominioExcecao()
    {
        var requisicao = new CriarUsuarioRequest("Joana", "joana@teste.com", "Senha@123", TipoUsuario.Comum);

        var usuarioExistente = Usuario.Criar("Joana", Email.Criar("joana@teste.com"), "hash", TipoUsuario.Comum);

        _usuarioRepositorioMock
            .Setup(repositorio => repositorio.ObterPorEmailAsync("joana@teste.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(usuarioExistente);

        var acao = () => _usuarioServico.CriarAsync(requisicao);

        await acao.Should().ThrowAsync<DominioExcecao>();

        _publicadorEventosMock.Verify(
            publicador => publicador.PublicarUsuarioCriadoAsync(It.IsAny<UsuarioCriadoEvento>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task ObterPorIdAsync_ComIdInexistente_DeveLancarDominioExcecao()
    {
        _usuarioRepositorioMock
            .Setup(repositorio => repositorio.ObterPorIdAsync("id-inexistente", It.IsAny<CancellationToken>()))
            .ReturnsAsync((Usuario?)null);

        var acao = () => _usuarioServico.ObterPorIdAsync("id-inexistente");

        await acao.Should().ThrowAsync<DominioExcecao>();
    }

    [Fact]
    public async Task RemoverAsync_ComUsuarioExistente_DeveRemoverSemPublicarEvento()
    {
        // UsuarioCriadoEvento é publicado apenas na criação (fluxo de boas-vindas); a remoção
        // não deve publicar esse evento, pois não há notificação semanticamente correspondente.
        var usuario = Usuario.Criar("Joana", Email.Criar("joana@teste.com"), "hash", TipoUsuario.Comum);
        usuario.DefinirId("id-1");

        _usuarioRepositorioMock
            .Setup(repositorio => repositorio.ObterPorIdAsync("id-1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(usuario);

        await _usuarioServico.RemoverAsync("id-1");

        _usuarioRepositorioMock.Verify(repositorio => repositorio.RemoverAsync("id-1", It.IsAny<CancellationToken>()), Times.Once);
        _publicadorEventosMock.Verify(
            publicador => publicador.PublicarUsuarioCriadoAsync(It.IsAny<UsuarioCriadoEvento>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
