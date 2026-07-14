namespace FcgUsuarios.Application.Interfaces;

/// <summary>
/// Abstração para geração e verificação de hash de senha (BCrypt na Infraestrutura).
/// </summary>
public interface IServicoHashSenha
{
    string GerarHash(string senhaTextoPuro);

    bool Verificar(string senhaTextoPuro, string senhaHash);
}
