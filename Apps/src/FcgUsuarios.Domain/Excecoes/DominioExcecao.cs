namespace FcgUsuarios.Domain.Excecoes;

/// <summary>
/// Exceção lançada quando uma regra de negócio do domínio é violada.
/// </summary>
public sealed class DominioExcecao : Exception
{
    public DominioExcecao(string mensagem) : base(mensagem)
    {
    }
}
