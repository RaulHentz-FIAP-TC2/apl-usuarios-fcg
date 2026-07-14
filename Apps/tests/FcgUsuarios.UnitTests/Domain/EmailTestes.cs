using FcgUsuarios.Domain.Excecoes;
using FcgUsuarios.Domain.ObjetosDeValor;
using FluentAssertions;
using Xunit;

namespace FcgUsuarios.UnitTests.Domain;

public class EmailTestes
{
    [Theory]
    [InlineData("usuario@teste.com")]
    [InlineData("USUARIO@Teste.COM")]
    [InlineData("nome.sobrenome@dominio.com.br")]
    public void Criar_ComEmailValido_DeveCriarEmailNormalizado(string enderecoValido)
    {
        var email = Email.Criar(enderecoValido);

        email.Endereco.Should().Be(enderecoValido.Trim().ToLowerInvariant());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("emailinvalido")]
    [InlineData("email@")]
    [InlineData("@dominio.com")]
    public void Criar_ComEmailInvalido_DeveLancarDominioExcecao(string enderecoInvalido)
    {
        var acao = () => Email.Criar(enderecoInvalido);

        acao.Should().Throw<DominioExcecao>();
    }

    [Fact]
    public void Criar_ComEmailNulo_DeveLancarDominioExcecao()
    {
        var acao = () => Email.Criar(null!);

        acao.Should().Throw<DominioExcecao>();
    }
}
