using FcgUsuarios.Domain.Enums;
using FcgUsuarios.Domain.Excecoes;
using FcgUsuarios.Domain.ObjetosDeValor;

namespace FcgUsuarios.Domain.Entidades;

/// <summary>
/// Entidade central do domínio de usuários. Concentra as regras de criação
/// e atualização de um usuário da plataforma FCG.
/// </summary>
public sealed class Usuario
{
    public string Id { get; private set; }
    public string Nome { get; private set; }
    public Email Email { get; private set; }
    public string SenhaHash { get; private set; }
    public TipoUsuario Tipo { get; private set; }
    public DateTime CriadoEm { get; private set; }

    private Usuario(string id, string nome, Email email, string senhaHash, TipoUsuario tipo, DateTime criadoEm)
    {
        Id = id;
        Nome = nome;
        Email = email;
        SenhaHash = senhaHash;
        Tipo = tipo;
        CriadoEm = criadoEm;
    }

    /// <summary>
    /// Cria um novo usuário. O id é gerado pela infraestrutura de persistência
    /// (ObjectId do MongoDB), portanto aqui recebemos uma string vazia até a
    /// gravação, que devolverá o identificador definitivo.
    /// </summary>
    public static Usuario Criar(string nome, Email email, string senhaHash, TipoUsuario tipo)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new DominioExcecao("O nome é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(senhaHash))
        {
            throw new DominioExcecao("A senha do usuário é obrigatória.");
        }

        return new Usuario(string.Empty, nome.Trim(), email, senhaHash, tipo, DateTime.UtcNow);
    }

    /// <summary>
    /// Reconstitui um usuário já existente a partir dos dados persistidos.
    /// </summary>
    public static Usuario Reconstituir(string id, string nome, Email email, string senhaHash, TipoUsuario tipo, DateTime criadoEm)
    {
        return new Usuario(id, nome, email, senhaHash, tipo, criadoEm);
    }

    public void DefinirId(string id)
    {
        Id = id;
    }

    public void AtualizarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new DominioExcecao("O nome é obrigatório.");
        }

        Nome = nome.Trim();
    }

    public void AtualizarEmail(Email email)
    {
        Email = email;
    }

    public void AtualizarSenhaHash(string senhaHash)
    {
        if (string.IsNullOrWhiteSpace(senhaHash))
        {
            throw new DominioExcecao("A senha do usuário é obrigatória.");
        }

        SenhaHash = senhaHash;
    }
}
