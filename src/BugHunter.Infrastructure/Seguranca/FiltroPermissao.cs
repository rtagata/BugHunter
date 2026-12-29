// Fase 4 - Passo 12
using BugHunter.Domain;

namespace BugHunter.Infrastructure;

// Filtro de permissao usa a claim de repositorios do token JWT para
// decidir o que a busca pode devolver. Proibido nem entra no resultado.
public static class FiltroPermissao
{
    // Mantem so trechos de repositorios permitidos na claim.
    public static List<TrechoCodigo> Filtrar(
        IEnumerable<TrechoCodigo> trechos, string claimRepositorios)
    {
        var permitidos = claimRepositorios
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(r => r.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return trechos
            .Where(t => permitidos.Contains(t.Repositorio))
            .ToList();
    }
}