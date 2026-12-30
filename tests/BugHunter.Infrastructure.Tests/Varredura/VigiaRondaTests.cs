// Fase 5 - Passo 13
using BugHunter.Domain;
using BugHunter.Infrastructure;
using Xunit.Abstractions;

namespace BugHunter.Infrastructure.Tests;

// Teste do vigia com evidencia rotulada: nunca varrido entra, vencido
// entra, recente e pausado ficam fora, ronda registra a hora.
public sealed class VigiaRondaTests(ITestOutputHelper saida)
{
    // Confere quem entra na ronda e o registro da varredura.
    [Fact]
    public async Task RondaVarreSoQuemEstaNaHora()
    {
        var agora = DateTimeOffset.UtcNow;

        var nuncaVarrido = new RepositorioVigiado(
            "https://github.com/rtagata/BugHunter");
        var vencido = new RepositorioVigiado(
            "https://github.com/rtagata/alvo-pagamentos");
        vencido.RegistrarVarredura(agora.AddHours(-7));
        var recente = new RepositorioVigiado(
            "https://github.com/rtagata/alvo-api");
        recente.RegistrarVarredura(agora.AddHours(-1));
        var pausado = new RepositorioVigiado(
            "https://github.com/rtagata/alvo-calculo");
        pausado.Pausar();

        var vigia = new VigiaRonda();
        var analisados = new List<string>();
        var varridos = await vigia.ExecutarRondaAsync(
            [nuncaVarrido, vencido, recente, pausado],
            agora,
            ficha =>
            {
                analisados.Add(ficha.Nome);
                return Task.CompletedTask;
            });

        saida.WriteLine(
            $"Caso ronda: varridos={string.Join(',', varridos)} esperado=BugHunter,alvo-pagamentos");
        Assert.Equal(["BugHunter", "alvo-pagamentos"], varridos);
        Assert.Equal(varridos, analisados);
        saida.WriteLine(
            $"Caso registro: ultimaVarredura={nuncaVarrido.UltimaVarredura} esperado={agora}");
        Assert.Equal(agora, nuncaVarrido.UltimaVarredura);
    }
}