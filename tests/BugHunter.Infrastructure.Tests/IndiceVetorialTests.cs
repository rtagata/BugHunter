// Fase 2 - Passo 5
using BugHunter.Domain;
using BugHunter.Infrastructure;
using Xunit.Abstractions;

namespace BugHunter.Infrastructure.Tests;

// Teste do indice vetorial com evidencia rotulada: indexa dois trechos
// e confere que a busca por significado acha o trecho certo primeiro.
public sealed class IndiceVetorialTests(ITestOutputHelper saida)
{
    // Confere indexacao e busca semantica com nota impressa.
    [Fact]
    public async Task BuscaPorSignificadoAchaTrechoCerto()
    {
        using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
        var indice = new IndiceVetorial(http, new GeradorDeEmbedding(http));
        await indice.GarantirColecaoAsync();

        await indice.IndexarAsync(new TrechoCodigo("repo-teste", "src/Conta.cs", 1, 5,
            "public void Transferir(decimal valor) { Saldo -= valor; }"));
        await indice.IndexarAsync(new TrechoCodigo("repo-teste", "src/Relatorio.cs", 1, 5,
            "public string GerarRelatorioPdf() { return \"relatorio\"; }"));

        var resultados = await indice.BuscarAsync(
            "onde o saldo da conta e debitado na transferencia?");

        foreach (var (trecho, nota) in resultados)
            saida.WriteLine($"Resultado: {trecho.Arquivo} linhas {trecho.LinhaInicio}-{trecho.LinhaFim} nota={nota:F4}");

        Assert.NotEmpty(resultados);
        Assert.Equal("src/Conta.cs", resultados[0].Trecho.Arquivo);
        saida.WriteLine($"Caso busca semantica: primeiro={resultados[0].Trecho.Arquivo} esperado=src/Conta.cs");
    }
}