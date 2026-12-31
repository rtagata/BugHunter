// Fase 6 - Passo 15
using BugHunter.Infrastructure;
using Xunit.Abstractions;

namespace BugHunter.Infrastructure.Tests;

// Teste de cache e custo com evidencia rotulada: acerto na mesma chave,
// isolamento por usuario e revisao, conta de custo somada.
public sealed class CacheECustoTests(ITestOutputHelper saida)
{
    // Confere isolamento do cache e soma do contador.
    [Fact]
    public void CacheIsoladoEContaCusto()
    {
        var cache = new CacheAnalise();
        cache.Guardar("BugHunter", "abc123", "rafael", "2 achados");

        var acerto = cache.Buscar("BugHunter", "abc123", "rafael");
        saida.WriteLine($"Caso acerto: {acerto} esperado=2 achados");
        Assert.Equal("2 achados", acerto);

        var outroUsuario = cache.Buscar("BugHunter", "abc123", "outra-pessoa");
        saida.WriteLine($"Caso outro usuario: {outroUsuario ?? "nulo"} esperado=nulo");
        Assert.Null(outroUsuario);

        var revisaoNova = cache.Buscar("BugHunter", "def456", "rafael");
        saida.WriteLine($"Caso revisao nova: {revisaoNova ?? "nulo"} esperado=nulo");
        Assert.Null(revisaoNova);

        var contador = new ContadorCusto();
        contador.Registrar(1000, 500, 0.01m, 0.03m);
        contador.Registrar(2000, 1000, 0.01m, 0.03m);
        saida.WriteLine(
            $"Caso custo: chamadas={contador.Chamadas} entrada={contador.TokensEntrada} saida={contador.TokensSaida} custo={contador.CustoTotal}");
        Assert.Equal(2, contador.Chamadas);
        Assert.Equal(3000, contador.TokensEntrada);
        Assert.Equal(0.075m, contador.CustoTotal);
    }
}