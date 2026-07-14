using FcgUsuarios.Infrastructure.Persistencia.Mapeamentos;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace FcgUsuarios.Infrastructure.Persistencia;

/// <summary>
/// Encapsula o client MongoDB e expõe as collections utilizadas pela
/// aplicação de usuários.
/// </summary>
public sealed class MongoDbContexto
{
    private readonly IMongoDatabase _bancoDados;

    public MongoDbContexto(IOptions<ConfiguracoesMongoDb> configuracoes)
    {
        var client = new MongoClient(configuracoes.Value.ConnectionString);
        _bancoDados = client.GetDatabase(configuracoes.Value.NomeBancoDados);
    }

    public IMongoCollection<UsuarioDocumento> Usuarios => _bancoDados.GetCollection<UsuarioDocumento>("usuarios");
}
