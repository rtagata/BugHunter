// Fase 4 - Passo 11
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace BugHunter.Infrastructure;

// Emissor de token cria e valida o cracha JWT do BugHunter.
// Claims carregam identidade, papel e repositorios permitidos.
// A chave de assinatura vem de fora do codigo, por configuracao.
public sealed class EmissorDeToken(string chaveAssinatura)
{
    private const string Emissor = "bughunter";
    private const string Publico = "bughunter-painel";

    // Emite token de 1 hora com identidade, papel e acessos.
    public string Emitir(string usuario, string papel, string[] repositorios)
    {
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chaveAssinatura));
        var credencial = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);

        var claims = new Dictionary<string, object>
        {
            [JwtRegisteredClaimNames.Sub] = usuario,
            ["papel"] = papel,
            ["repositorios"] = string.Join(',', repositorios)
        };

        var descritor = new SecurityTokenDescriptor
        {
            Issuer = Emissor,
            Audience = Publico,
            Claims = claims,
            Expires = DateTime.UtcNow.AddHours(1),
            SigningCredentials = credencial
        };

        return new JsonWebTokenHandler().CreateToken(descritor);
    }

    // Valida assinatura, emissor, publico e validade do token.
    public async Task<TokenValidationResult> ValidarAsync(string token)
    {
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chaveAssinatura));
        var parametros = new TokenValidationParameters
        {
            ValidIssuer = Emissor,
            ValidAudience = Publico,
            IssuerSigningKey = chave,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };

        return await new JsonWebTokenHandler()
            .ValidateTokenAsync(token, parametros);
    }
}