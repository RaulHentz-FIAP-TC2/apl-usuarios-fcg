using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.IdGenerators;

namespace FcgUsuarios.Infrastructure.Persistencia.Mapeamentos;

/// <summary>
/// Registra o mapeamento BSON do documento de usuário. O Id é armazenado
/// como ObjectId no MongoDB, mas exposto como string para a aplicação.
/// </summary>
public static class UsuarioMap
{
    public static void Registrar()
    {
        if (BsonClassMap.IsClassMapRegistered(typeof(UsuarioDocumento)))
        {
            return;
        }

        BsonClassMap.RegisterClassMap<UsuarioDocumento>(mapa =>
        {
            mapa.AutoMap();
            mapa.MapIdProperty(u => u.Id)
                .SetIdGenerator(StringObjectIdGenerator.Instance)
                .SetSerializer(new MongoDB.Bson.Serialization.Serializers.StringSerializer(BsonType.ObjectId));
            mapa.SetIgnoreExtraElements(true);
        });
    }
}
