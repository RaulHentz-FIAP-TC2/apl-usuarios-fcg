using FcgUsuarios.Domain.Excecoes;
using FcgUsuarios.Domain.ObjetosDeValor;
using FluentAssertions;
using Xunit;

namespace FcgUsuarios.UnitTests.Domain;

public class SenhaTestes
{
    [Theory]
    [InlineData("Senha@123")]
    [InlineData("Outra#Senha1")]
    public void Criar_ComSenhaValida_DeveCriarSenha(string senhaValida)
    {
        var senha = Senha.Criar(senhaValida);

        senha.Valor.Should().Be(senhaValida);
    }

    [Theory]
    [InlineData("Ab1@")]              // menos de 8 caracteres
    [InlineData("senha@123")]         // sem letra maiúscula
    [InlineData("SENHA@123")]         // sem letra minúscula
    [InlineData("SenhaSemEspecial1")] // sem caractere especial
    [InlineData("")]                  // vazia
    public void Criar_ComSenhaInvalida_DeveLancarDominioExcecao(string senhaInvalida)
    {
        var acao = () => Senha.Criar(senhaInvalida);

        acao.Should().Throw<DominioExcecao>();
    }
}
