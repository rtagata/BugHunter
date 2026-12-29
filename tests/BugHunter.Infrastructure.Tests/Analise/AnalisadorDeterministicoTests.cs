// Fase 3 - Passo 7
using BugHunter.Infrastructure;
using Xunit.Abstractions;

namespace BugHunter.Infrastructure.Tests;

// Teste do analisador deterministico com evidencia rotulada: codigo com
// os tres defeitos conhecidos e codigo limpo que nao pode gerar achado.
public sealed class AnalisadorDeterministicoTests(ITestOutputHelper saida)
{
    // Confere que as tres regras acham o defeito e o limpo passa.
    [Fact]
    public void AchaDefeitosCertosEIgnoraCodigoLimpo()
    {
        var analisador = new AnalisadorDeterministico();

        var comDefeito = """
                         public class Conta
                         {
                             private double saldo;
                             private string senhaAdmin = "123456";
                             public void Sacar()
                             {
                                 try { saldo -= 10; }
                                 catch { }
                             }
                         }
                         """;

        var achados = analisador.Analisar("alvo", "src/Conta.cs", comDefeito);
        foreach (var a in achados)
            saida.WriteLine($"Achado: {a.Regra} linha={a.Linha} bandeira={a.Bandeira} {a.Descricao}");

        Assert.Equal(3, achados.Count);
        Assert.Contains(achados, a => a.Regra == "dinheiro-double" && a.Linha == 3);
        Assert.Contains(achados, a => a.Regra == "segredo-no-codigo" && a.Linha == 4);
        Assert.Contains(achados, a => a.Regra == "excecao-engolida");

        var limpo = """
                    public class Conta
                    {
                        private decimal saldo;
                        public void Sacar() { saldo -= 10m; }
                    }
                    """;

        var nenhum = analisador.Analisar("alvo", "src/Conta.cs", limpo);
        saida.WriteLine($"Caso codigo limpo: achados={nenhum.Count} esperado=0");
        Assert.Empty(nenhum);
    }
}