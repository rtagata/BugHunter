// Fase 3 - Passo 8
using BugHunter.Infrastructure;
using Xunit.Abstractions;

namespace BugHunter.Infrastructure.Tests;

// Teste das ferramentas de investigacao com evidencia rotulada: ler
// arquivo numerado e analisar arquivo com defeito conhecido.
public sealed class FerramentasInvestigacaoTests(ITestOutputHelper saida)
{
    // Confere leitura numerada e analise deterministica pela ferramenta.
    [Fact]
    public void LeArquivoNumeradoEAnalisaDefeito()
    {
        var pasta = Directory.CreateDirectory(
            Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString())).FullName;
        Directory.CreateDirectory(Path.Combine(pasta, "src"));
        File.WriteAllText(Path.Combine(pasta, "src", "Conta.cs"), """
                                                                  public class Conta
                                                                  {
                                                                      private double saldo;
                                                                  }
                                                                  """);

        var http = new HttpClient();
        var ferramentas = new FerramentasInvestigacao(
            new IndiceVetorial(http, new GeradorDeEmbedding(http)),
            new AnalisadorDeterministico());

        var leitura = ferramentas.LerArquivo(pasta, "src/Conta.cs");
        saida.WriteLine(leitura);
        Assert.Contains("3:     private double saldo;", leitura);

        var achados = ferramentas.AnalisarArquivo("alvo", pasta, "src/Conta.cs");
        foreach (var a in achados)
            saida.WriteLine($"Achado: {a.Regra} linha={a.Linha} {a.Descricao}");
        Assert.Single(achados);
        Assert.Equal("dinheiro-double", achados[0].Regra);
    }
}