using System.Text.RegularExpressions;
using FcgUsuarios.Domain.Excecoes;

namespace FcgUsuarios.Domain.ObjetosDeValor;

/// <summary>
/// Value object que garante que um endereço de e-mail é sempre válido dentro do domínio.
/// </summary>
public sealed partial class Email : IEquatable<Email>
{
    public string Endereco { get; }

    private Email(string endereco)
    {
        Endereco = endereco;
    }

    public static Email Criar(string endereco)
    {
        if (string.IsNullOrWhiteSpace(endereco))
        {
            throw new DominioExcecao("O e-mail é obrigatório.");
        }

        var enderecoNormalizado = endereco.Trim().ToLowerInvariant();

        if (!ExpressaoEmail().IsMatch(enderecoNormalizado))
        {
            throw new DominioExcecao("O e-mail informado não é válido.");
        }

        return new Email(enderecoNormalizado);
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex ExpressaoEmail();

    public bool Equals(Email? other) => other is not null && Endereco == other.Endereco;

    public override bool Equals(object? obj) => Equals(obj as Email);

    public override int GetHashCode() => Endereco.GetHashCode();

    public override string ToString() => Endereco;
}
