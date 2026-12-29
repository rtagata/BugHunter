// Fase 4 - Passo 12
using BugHunter.Domain;
using BugHunter.Infrastructure;
using Xunit.Abstractions;

namespace BugHunter.Infrastructure.Tests;

// Teste dos guardrails com evidencia rotulada: segredo mascarado sem
// vazar e trecho proibido fora do resultado da busca.
public sealed class GuardrailsTests(ITestOutputHelper saida)
{
    // Confere mascara de segredo e filtro por permissao.
    [Fact]
    public void MascaraSegredoEFiltraProibido()
    {
        var texto = "senha = \"abc123\" cpf 123.456.789-09 cartao 1234 5678 9012 3456";
        var mascarado = MascaraSegredos.Mascarar(texto);
        saida.WriteLine($"Caso mascara: {mascarado}");
        Assert.DoesNotContain("abc123", mascarado);
        Assert.DoesNotContain("123.456.789-09", mascarado);
        Assert.DoesNotContain("1234 5678", mascarado);

        var trechos = new List<TrechoCodigo>
        {
            new("BugHunter", "src/A.cs", 1, 2, "codigo permitido"),
            new("segredo-empresa", "src/B.cs", 1, 2, "codigo proibido")
        };
        var filtrados = FiltroPermissao.Filtrar(trechos, "BugHunter,alvo-pagamentos");
        saida.WriteLine(
            $"Caso filtro: ficaram={filtrados.Count} esperado=1 repositorio={filtrados[0].Repositorio}");
        Assert.Single(filtrados);
        Assert.Equal("BugHunter", filtrados[0].Repositorio);
    }
}