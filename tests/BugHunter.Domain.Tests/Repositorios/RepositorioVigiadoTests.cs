// Fase 1 - Passo 2
using BugHunter.Domain;
using Xunit.Abstractions;

namespace BugHunter.Domain.Tests;

// Testes da ficha do repositorio vigiado com evidencia rotulada,
// conferindo nome extraido da URL, ronda por intervalo e pausa.
public sealed class RepositorioVigiadoTests(ITestOutputHelper saida)
{
    // Confere a ronda: nunca varreu, dentro do intervalo e vencido.
    [Fact]
    public void RondaRespeitaIntervaloEPausa()
    {
        var repo = new RepositorioVigiado(
            "https://github.com/rtagata/BugHunter-Alvo-DotNet-Pagamentos");
        var agora = DateTimeOffset.UtcNow;

        saida.WriteLine($"Caso 1 nascimento: nome={repo.Nome} intervalo={repo.IntervaloRonda} ativo={repo.Ativo} horaDaRonda={repo.HoraDaRonda(agora)} esperado=True");
        Assert.Equal("BugHunter-Alvo-DotNet-Pagamentos", repo.Nome);
        Assert.Equal(TimeSpan.FromHours(6), repo.IntervaloRonda);
        Assert.True(repo.HoraDaRonda(agora));

        repo.RegistrarVarredura(agora);
        saida.WriteLine($"Caso 2 acabou de varrer: horaDaRonda={repo.HoraDaRonda(agora.AddHours(2))} esperado=False");
        Assert.False(repo.HoraDaRonda(agora.AddHours(2)));

        saida.WriteLine($"Caso 3 intervalo vencido: horaDaRonda={repo.HoraDaRonda(agora.AddHours(7))} esperado=True");
        Assert.True(repo.HoraDaRonda(agora.AddHours(7)));

        repo.Pausar();
        saida.WriteLine($"Caso 4 pausado: ativo={repo.Ativo} horaDaRonda={repo.HoraDaRonda(agora.AddHours(7))} esperado=False");
        Assert.False(repo.HoraDaRonda(agora.AddHours(7)));
    }

    // Confere que URL invalida e ronda curta demais sao recusadas.
    [Fact]
    public void FichaInvalidaERecusada()
    {
        var erroEndereco = Assert.Throws<ArgumentException>(() =>
            new RepositorioVigiado("nao-e-url"));
        saida.WriteLine($"Caso 5 URL invalida recusada: {erroEndereco.Message}");

        var erroIntervalo = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new RepositorioVigiado("https://github.com/rtagata/BugHunter",
                TimeSpan.FromMinutes(10)));
        saida.WriteLine($"Caso 6 ronda de 10 minutos recusada: {erroIntervalo.Message}");
    }
}