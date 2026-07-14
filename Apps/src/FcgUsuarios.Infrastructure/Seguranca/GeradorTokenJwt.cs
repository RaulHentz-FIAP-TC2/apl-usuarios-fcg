using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FcgUsuarios.Application.Interfaces;
using FcgUsuarios.Domain.Entidades;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FcgUsuarios.Infrastructure.Seguranca;

/// <summary>
/// Gera o token JWT contendo as claims necessárias para autenticação e
/// autorização (sub, email, tipo) nos demais microsserviços da plataforma.
/// </summary>
public sealed class GeradorTokenJwt : IGeradorTokenJwt
{
    private readonly ConfiguracoesJwt _configuracoes;

    public GeradorTokenJwt(IOptions<ConfiguracoesJwt> configuracoes)
    {
        _configuracoes = configuracoes.Value;
    }

    public (string Token, DateTime ExpiraEm) Gerar(Usuario usuario)
    {
        var expiraEm = DateTime.UtcNow.AddMinutes(_configuracoes.MinutosExpiracao);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Id),
            // ClaimTypes.NameIdentifier explícito: o ASP.NET Core não mapeia "sub" para essa
            // claim automaticamente quando MapInboundClaims é desabilitado (padrão usado pelos
            // demais microsserviços), então outros serviços que leem User.Identity.Name/
            // NameIdentifier diretamente dependem dela estar presente.
            new Claim(ClaimTypes.NameIdentifier, usuario.Id),
            new Claim(JwtRegisteredClaimNames.Email, usuario.Email.Endereco),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim(ClaimTypes.Role, usuario.Tipo.ToString()),
            new Claim("tipo", usuario.Tipo.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuracoes.ChaveSecreta));
        var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuracoes.Emissor,
            audience: _configuracoes.Audiencia,
            claims: claims,
            expires: expiraEm,
            signingCredentials: credenciais);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiraEm);
    }
}
