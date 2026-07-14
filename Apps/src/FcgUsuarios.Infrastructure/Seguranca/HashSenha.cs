using FcgUsuarios.Application.Interfaces;

namespace FcgUsuarios.Infrastructure.Seguranca;

/// <summary>
/// Implementa hash e verificação de senha utilizando BCrypt, algoritmo
/// adequado por incluir salt automático e custo computacional ajustável,
/// mitigando ataques de força bruta e rainbow tables.
/// </summary>
public sealed class HashSenha : IServicoHashSenha
{
    public string GerarHash(string senhaTextoPuro) => BCrypt.Net.BCrypt.HashPassword(senhaTextoPuro);

    public bool Verificar(string senhaTextoPuro, string senhaHash) => BCrypt.Net.BCrypt.Verify(senhaTextoPuro, senhaHash);
}
