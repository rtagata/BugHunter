// Fase 1 - Passo 3
using BugHunter.Domain;
using Microsoft.EntityFrameworkCore;

namespace BugHunter.Infrastructure;

// Guarda e lista achados no banco, sem duplicar o mesmo problema.
// A impressao digital e a identidade: achado repetido nao entra de novo,
// e a bandeira que o desenvolvedor ja marcou fica preservada.
public sealed class RepositorioDeAchados(BugHunterDbContext banco)
{
    // Guarda o achado se a impressao digital ainda nao existir.
    public async Task<bool> GuardarSeNovoAsync(Achado achado, CancellationToken ct = default)
    {
        var existe = await banco.Achados
            .AnyAsync(a => a.ImpressaoDigital == achado.ImpressaoDigital, ct);
        if (existe) return false;
        ;

        banco.Achados.Add(achado);
        await banco.SaveChangesAsync(ct);
        return true;
    }

    // Lista todos os achados guardados, piores primeiro.
    public async Task<List<Achado>> ListarAsync(CancellationToken ct = default) =>
        await banco.Achados
            .OrderByDescending(a => a.Gravidade)
            .ThenByDescending(a => a.Confianca)
            .ToListAsync(ct);
}