// Fase 3 - Passo 10
using BugHunter.Domain;
using BugHunter.Infrastructure;
using Xunit.Abstractions;

namespace BugHunter.Infrastructure.Tests;

// Teste do conferente com evidencia rotulada: codigo que deixa saldo
// negativo contra a regra escrita de que isso nunca pode acontecer.
public sealed class ConferenteDocumentacaoTests(ITestOutputHelper saida)
{
    // Confere divergencia citando codigo e regra.
    [Fact]
    public async Task CodigoContraRegraViraAchadoComCitacao()
    {
        var codigo = new TrechoCodigo("alvo", "src/Conta.cs", 1, 5, """
                                                                    public class Conta
                                                                    {
                                                                        private decimal saldo = 100m;
                                                                        public void Sacar(decimal valor) { saldo -= valor; }
                                                                    }
                                                                    """);
        var regra = new TrechoDocumento(
            "regras-pagamentos.md", "md",
            "Transferencia nunca pode deixar o saldo da conta negativo.");

        var conferente = new ConferenteDocumentacao(
            new HttpClient { Timeout = TimeSpan.FromMinutes(5) });

        var achado = await conferente.ConferirAsync(codigo, regra);
        saida.WriteLine(achado is null
            ? "Caso divergencia: absolveu"
            : $"Caso divergencia: {achado.Arquivo} linha={achado.Linha} regra={achado.Regra} {achado.Descricao}");

        Assert.NotNull(achado);
        Assert.Contains("regras-pagamentos.md", achado!.Descricao);
    }
}