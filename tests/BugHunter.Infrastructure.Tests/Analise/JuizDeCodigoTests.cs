// Fase 3 - Passo 9
using BugHunter.Domain;
using BugHunter.Infrastructure;
using Xunit.Abstractions;

namespace BugHunter.Infrastructure.Tests;

// Teste do juiz com evidencia rotulada: trecho com bug claro de saldo
// negativo passa pela varredura e pelo julgamento ate virar achado.
public sealed class JuizDeCodigoTests(ITestOutputHelper saida)
{
    // Confere suspeita e veredito sobre bug claro.
    [Fact]
    public async Task SuspeitaEJulgamentoAchamBugClaro()
    {
        var trecho = new TrechoCodigo("alvo", "src/Conta.cs", 1, 6, """
                                                                    public class Conta
                                                                    {
                                                                        private decimal saldo = 100m;
                                                                        public void Sacar(decimal valor) { saldo -= valor; }
                                                                        // saque sem conferir saldo: conta fica negativa
                                                                    }
                                                                    """);

        var juiz = new JuizDeCodigo(
            new HttpClient { Timeout = TimeSpan.FromMinutes(5) });

        var suspeita = await juiz.TemSuspeitaAsync(trecho);
        saida.WriteLine($"Caso varredura: suspeita={suspeita} esperado=True");

        var achado = await juiz.JulgarAsync(trecho);
        saida.WriteLine(achado is null
            ? "Caso julgamento: absolveu"
            : $"Caso julgamento: regra={achado.Regra} linha={achado.Linha} gravidade={achado.Gravidade} confianca={achado.Confianca} {achado.Descricao}");

        Assert.True(suspeita);
        Assert.NotNull(achado);
    }
}