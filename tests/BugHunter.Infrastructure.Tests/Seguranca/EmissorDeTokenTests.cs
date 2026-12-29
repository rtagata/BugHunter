// Fase 4 - Passo 11
using BugHunter.Infrastructure;
using Xunit.Abstractions;

namespace BugHunter.Infrastructure.Tests;

// Teste do emissor com evidencia rotulada: token valido passa com as
// claims certas, token adulterado e recusado.
public sealed class EmissorDeTokenTests(ITestOutputHelper saida)
{
    // Confere emissao, claims e recusa de adulteracao.
    [Fact]
    public async Task TokenValidoPassaEAdulteradoRecusa()
    {
        var emissor = new EmissorDeToken(
            "chave-de-estudo-com-mais-de-32-caracteres");

        var token = emissor.Emitir(
            "rafael", "administrador", ["BugHunter", "alvo-pagamentos"]);
        saida.WriteLine($"Token emitido: {token[..40]}...");

        var valido = await emissor.ValidarAsync(token);
        saida.WriteLine($"Caso token valido: isValid={valido.IsValid} esperado=True");
        Assert.True(valido.IsValid);
        Assert.Equal("rafael", valido.Claims["sub"]);
        Assert.Equal("administrador", valido.Claims["papel"]);
        saida.WriteLine(
            $"Caso claims: sub={valido.Claims["sub"]} papel={valido.Claims["papel"]} repositorios={valido.Claims["repositorios"]}");

        var adulterado = token[..^2] + "xx";
        var recusado = await emissor.ValidarAsync(adulterado);
        saida.WriteLine($"Caso adulterado: isValid={recusado.IsValid} esperado=False");
        Assert.False(recusado.IsValid);
    }
}