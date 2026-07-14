namespace FcgUsuarios.Infrastructure.Persistencia.Mapeamentos;

/// <summary>
/// Modelo de persistência (documento) da collection "usuarios". Mantém a
/// entidade de domínio livre de detalhes de infraestrutura (ex.: BsonId).
/// </summary>
public sealed class UsuarioDocumento
{
    public string Id { get; set; } = string.Empty;

    public string Nome { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string SenhaHash { get; set; } = string.Empty;

    public int Tipo { get; set; }

    public DateTime CriadoEm { get; set; }
}
