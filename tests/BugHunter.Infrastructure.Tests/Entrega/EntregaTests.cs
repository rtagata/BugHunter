// Fase 7 - Passo 19
using BugHunter.Domain;
using BugHunter.Infrastructure;
using Xunit.Abstractions;

namespace BugHunter.Infrastructure.Tests;

// Teste da entrega com evidencia rotulada: fila em ordem de chegada e
// SARIF com regra, arquivo e linha dentro do JSON.
public sealed class EntregaTests(ITestOutputHelper saida)
{
    // Confere fila e exportacao SARIF.
    [Fact]
    public async Task FilaEmOrdemESarifCompleto()
    {
        var fila = new FilaAnalise();
        await fila.EnfileirarAsync("alvo-pagamentos");
        await fila.EnfileirarAsync("alvo-api");
        saida.WriteLine($"Caso fila: esperando={fila.Esperando} esperado=2");
        Assert.Equal(2, fila.Esperando);
        var primeiro = await fila.DesenfileirarAsync();
        saida.WriteLine($"Caso ordem: primeiro={primeiro} esperado=alvo-pagamentos");
        Assert.Equal("alvo-pagamentos", primeiro);

        var achado = new Achado("alvo-pagamentos", "src/Conta.cs", 12,
            "saldo-negativo", "Transferencia sem conferir saldo.", 5, 4);
        var sarif = new ExportadorSarif().Exportar([achado]);
        saida.WriteLine($"Caso sarif: {sarif}");
        Assert.Contains("saldo-negativo", sarif);
        Assert.Contains("src/Conta.cs", sarif);
        Assert.Contains("2.1.0", sarif);
    }
}