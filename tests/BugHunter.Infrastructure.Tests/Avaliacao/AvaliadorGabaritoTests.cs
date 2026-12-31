// Fase 6 - Passo 16
using BugHunter.Infrastructure;
using Xunit.Abstractions;

namespace BugHunter.Infrastructure.Tests;

// Teste do avaliador com evidencia rotulada: acertos, falso positivo e
// defeito escapando viram precisao e cobertura impressas.
public sealed class AvaliadorGabaritoTests(ITestOutputHelper saida)
{
    // Confere precisao e cobertura contra gabarito conhecido.
    [Fact]
    public void MedePrecisaoECobertura()
    {
        var gabarito = new[]
        {
            "dinheiro-double", "segredo-no-codigo", "excecao-engolida",
            "endpoint-sem-autorizacao", "sql-concatenado"
        };
        var achados = new[]
        {
            "dinheiro-double", "segredo-no-codigo", "excecao-engolida",
            "endpoint-sem-autorizacao", "falso-positivo"
        };

        var avaliador = new AvaliadorGabarito();
        var (precisao, cobertura, acertos) = avaliador.Avaliar(achados, gabarito);

        saida.WriteLine(
            $"Caso eval: acertos={acertos} precisao={precisao:P0} cobertura={cobertura:P0} esperado=4 acertos, 80%, 80%");
        Assert.Equal(4, acertos);
        Assert.Equal(0.8, precisao, precision: 2);
        Assert.Equal(0.8, cobertura, precision: 2);
    }
}