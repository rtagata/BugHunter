// Fase 5 - Passo 14
using BugHunter.Domain;
using BugHunter.Infrastructure;
using Xunit.Abstractions;

namespace BugHunter.Infrastructure.Tests;

// Teste da correcao aprovada com evidencia rotulada: sem aprovacao nao
// aplica, com prova vira verde, teste reprovado mantem vermelho.
public sealed class CorrecaoAprovadaTests(ITestOutputHelper saida)
{
    // Confere os tres caminhos da correcao.
    [Fact]
    public async Task CorrecaoSoComAprovacaoEProva()
    {
        var servico = new CorrecaoAprovada();

        var semAprovacao = NovoAchado();
        var aplicou = false;
        var resultado1 = await servico.AplicarAsync(
            semAprovacao, false,
            () => { aplicou = true; return Task.CompletedTask; },
            () => Task.FromResult(true));
        saida.WriteLine($"Caso sem aprovacao: {resultado1} aplicou={aplicou} esperado=False");
        Assert.False(aplicou);
        Assert.Equal(Bandeira.Vermelho, semAprovacao.Bandeira);

        var comProva = NovoAchado();
        var resultado2 = await servico.AplicarAsync(
            comProva, true,
            () => Task.CompletedTask,
            () => Task.FromResult(true));
        saida.WriteLine($"Caso com prova: {resultado2} bandeira={comProva.Bandeira}");
        Assert.Equal(Bandeira.Verde, comProva.Bandeira);
        Assert.NotNull(comProva.ProvaVerde);

        var reprovado = NovoAchado();
        var resultado3 = await servico.AplicarAsync(
            reprovado, true,
            () => Task.CompletedTask,
            () => Task.FromResult(false));
        saida.WriteLine($"Caso reprovado: {resultado3} bandeira={reprovado.Bandeira}");
        Assert.Equal(Bandeira.Vermelho, reprovado.Bandeira);
    }

    // Cria um achado vermelho de exemplo.
    private static Achado NovoAchado() => new(
        "BugHunter", "src/Conta.cs", 3, "dinheiro-double",
        "Dinheiro em double deveria ser decimal.", 4, 5);
}