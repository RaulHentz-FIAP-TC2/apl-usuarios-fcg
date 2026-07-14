using System.Text.RegularExpressions;
using FcgUsuarios.Domain.Excecoes;

namespace FcgUsuarios.Domain.ObjetosDeValor;

/// <summary>
/// Value object que valida a política de senha em texto puro antes de ela ser
/// transformada em hash pela camada de infraestrutura.
/// Regra: mínimo 8 caracteres, 1 maiúscula, 1 minúscula e 1 caractere especial.
/// </summary>
public sealed partial class Senha
{
    public string Valor { get; }

    private Senha(string valor)
    {
        Valor = valor;
    }

    public static Senha Criar(string senhaTextoPuro)
    {
        if (string.IsNullOrWhiteSpace(senhaTextoPuro))
        {
            throw new DominioExcecao("A senha é obrigatória.");
        }

        if (senhaTextoPuro.Length < 8)
        {
            throw new DominioExcecao("A senha deve ter no mínimo 8 caracteres.");
        }

        if (!ExpressaoLetraMaiuscula().IsMatch(senhaTextoPuro))
        {
            throw new DominioExcecao("A senha deve conter ao menos uma letra maiúscula.");
        }

        if (!ExpressaoLetraMinuscula().IsMatch(senhaTextoPuro))
        {
            throw new DominioExcecao("A senha deve conter ao menos uma letra minúscula.");
        }

        if (!ExpressaoCaractereEspecial().IsMatch(senhaTextoPuro))
        {
            throw new DominioExcecao("A senha deve conter ao menos um caractere especial.");
        }

        return new Senha(senhaTextoPuro);
    }

    [GeneratedRegex("[A-Z]")]
    private static partial Regex ExpressaoLetraMaiuscula();

    [GeneratedRegex("[a-z]")]
    private static partial Regex ExpressaoLetraMinuscula();

    [GeneratedRegex(@"[^a-zA-Z0-9]")]
    private static partial Regex ExpressaoCaractereEspecial();
}
