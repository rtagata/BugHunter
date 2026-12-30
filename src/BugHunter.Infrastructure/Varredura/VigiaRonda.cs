// Fase 5 - Passo 13
using BugHunter.Domain;

namespace BugHunter.Infrastructure;

// Vigia da ronda decide quem esta na hora de varrer e dispara a analise.
// Em producao o Worker chama o vigia periodicamente; o relogio entra como
// parametro para a decisao ser testavel sem esperar o intervalo real.
public sealed class VigiaRonda
{
    // Separa as fichas que estao na hora da ronda.
    public List<RepositorioVigiado> QuemEstaNaHora(
        IEnumerable<RepositorioVigiado> fichas, DateTimeOffset agora)
    {
        return fichas.Where(f => f.HoraDaRonda(agora)).ToList();
    }

    // Varre quem esta na hora, registra a varredura e devolve os nomes.
    public async Task<List<string>> ExecutarRondaAsync(
        IEnumerable<RepositorioVigiado> fichas,
        DateTimeOffset agora,
        Func<RepositorioVigiado, Task> analisar)
    {
        var varridos = new List<string>();
        foreach (var ficha in QuemEstaNaHora(fichas, agora))
        {
            await analisar(ficha);
            ficha.RegistrarVarredura(agora);
            varridos.Add(ficha.Nome);
        }
        return varridos;
    }
}