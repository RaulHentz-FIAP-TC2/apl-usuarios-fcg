using FcgUsuarios.Domain.Entidades;
using FcgUsuarios.Domain.Enums;
using FcgUsuarios.Domain.Interfaces;
using FcgUsuarios.Domain.ObjetosDeValor;
using FcgUsuarios.Infrastructure.Persistencia.Mapeamentos;
using MongoDB.Driver;

namespace FcgUsuarios.Infrastructure.Persistencia.Repositorios;

/// <summary>
/// Implementação do repositório de usuários utilizando MongoDB.Driver.
/// Realiza a conversão entre o documento persistido e a entidade de domínio.
/// </summary>
public sealed class UsuarioRepositorio : IUsuarioRepositorio
{
    private readonly IMongoCollection<UsuarioDocumento> _colecao;

    public UsuarioRepositorio(MongoDbContexto contexto)
    {
        _colecao = contexto.Usuarios;
    }

    public async Task<Usuario?> ObterPorIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var documento = await _colecao.Find(u => u.Id == id).FirstOrDefaultAsync(cancellationToken);
        return documento is null ? null : ParaEntidade(documento);
    }

    public async Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var emailNormalizado = email.Trim().ToLowerInvariant();
        var documento = await _colecao.Find(u => u.Email == emailNormalizado).FirstOrDefaultAsync(cancellationToken);
        return documento is null ? null : ParaEntidade(documento);
    }

    public async Task<IReadOnlyCollection<Usuario>> ObterTodosAsync(CancellationToken cancellationToken = default)
    {
        var documentos = await _colecao.Find(FilterDefinition<UsuarioDocumento>.Empty).ToListAsync(cancellationToken);
        return documentos.Select(ParaEntidade).ToList();
    }

    public async Task AdicionarAsync(Usuario usuario, CancellationToken cancellationToken = default)
    {
        var documento = ParaDocumento(usuario);
        await _colecao.InsertOneAsync(documento, cancellationToken: cancellationToken);
        usuario.DefinirId(documento.Id);
    }

    public async Task AtualizarAsync(Usuario usuario, CancellationToken cancellationToken = default)
    {
        var documento = ParaDocumento(usuario);
        await _colecao.ReplaceOneAsync(u => u.Id == usuario.Id, documento, cancellationToken: cancellationToken);
    }

    public async Task RemoverAsync(string id, CancellationToken cancellationToken = default)
    {
        await _colecao.DeleteOneAsync(u => u.Id == id, cancellationToken);
    }

    private static Usuario ParaEntidade(UsuarioDocumento documento) => Usuario.Reconstituir(
        documento.Id,
        documento.Nome,
        Email.Criar(documento.Email),
        documento.SenhaHash,
        (TipoUsuario)documento.Tipo,
        documento.CriadoEm);

    private static UsuarioDocumento ParaDocumento(Usuario usuario) => new()
    {
        Id = usuario.Id,
        Nome = usuario.Nome,
        Email = usuario.Email.Endereco,
        SenhaHash = usuario.SenhaHash,
        Tipo = (int)usuario.Tipo,
        CriadoEm = usuario.CriadoEm
    };
}
