using FcgUsuarios.Domain.Entidades;
using FcgUsuarios.Domain.Enums;
using FcgUsuarios.Domain.Excecoes;
using FcgUsuarios.Domain.ObjetosDeValor;
using FluentAssertions;
using Xunit;

namespace FcgUsuarios.UnitTests.Domain;

public class UsuarioTestes
{
    [Fact]
    public void Criar_ComDadosValidos_DeveCriarUsuario()
    {
        var email = Email.Criar("usuario@teste.com");

        var usuario = Usuario.Criar("João da Silva", email, "hash-fake", TipoUsuario.Comum);

        usuario.Nome.Should().Be("João da Silva");
        usuario.Email.Should().Be(email);
        usuario.SenhaHash.Should().Be("hash-fake");
        usuario.Tipo.Should().Be(TipoUsuario.Comum);
        usuario.Id.Should().BeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Criar_ComNomeInvalido_DeveLancarDominioExcecao(string nomeInvalido)
    {
        var email = Email.Criar("usuario@teste.com");

        var acao = () => Usuario.Criar(nomeInvalido, email, "hash-fake", TipoUsuario.Comum);

        acao.Should().Throw<DominioExcecao>();
    }

    [Fact]
    public void DefinirId_DeveAtribuirIdGeradoPelaPersistencia()
    {
        var email = Email.Criar("usuario@teste.com");
        var usuario = Usuario.Criar("Maria", email, "hash-fake", TipoUsuario.Administrador);

        usuario.DefinirId("id-gerado-123");

        usuario.Id.Should().Be("id-gerado-123");
    }

    [Fact]
    public void AtualizarNome_ComNomeValido_DeveAtualizar()
    {
        var email = Email.Criar("usuario@teste.com");
        var usuario = Usuario.Criar("Nome Antigo", email, "hash-fake", TipoUsuario.Comum);

        usuario.AtualizarNome("Nome Novo");

        usuario.Nome.Should().Be("Nome Novo");
    }
}
