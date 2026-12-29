// Fase 1 - Passo 1
using BugHunter.Domain;
using Xunit.Abstractions;

namespace BugHunter.Domain.Tests;

// Testes do Achado imprimindo evidencia rotulada de cada caso,
// para conferir a regra da bandeira lendo a saida, nao so o PASSOU.
public sealed class AchadoTests(ITestOutputHelper saida)
{
    // Confere nascimento vermelho, amarelo com motivo e verde com prova.
    [Fact]
    public void BandeiraSegueAsRegrasDoDesenvolvedor()
    {
        var achado = new Achado("BugHunter-Alvo-DotNet-Pagamentos",
            "src/ServicoTransferencia.cs", 42, "saldo-negativo",
            "Transferencia permite saldo ficar negativo", gravidade: 5, confianca: 4);

        saida.WriteLine($"Caso 1 nascimento: bandeira={achado.Bandeira} esperado=Vermelho digital={achado.ImpressaoDigital}");
        Assert.Equal(Bandeira.Vermelho, achado.Bandeira);

        achado.MarcarAmarelo("Risco aceito ate a proxima entrega",
            DateTimeOffset.UtcNow.AddDays(30));
        saida.WriteLine($"Caso 2 amarelo: bandeira={achado.Bandeira} motivo={achado.MotivoAmarelo} prazo={achado.PrazoAmarelo:yyyy-MM-dd}");
        Assert.Equal(Bandeira.Amarelo, achado.Bandeira);
        Assert.False(achado.AmareloVenceu(DateTimeOffset.UtcNow));
        Assert.True(achado.AmareloVenceu(DateTimeOffset.UtcNow.AddDays(31)));

        achado.MarcarVerde("dotnet test: 12 testes aprovados");
        saida.WriteLine($"Caso 3 verde: bandeira={achado.Bandeira} prova={achado.ProvaVerde}");
        Assert.Equal(Bandeira.Verde, achado.Bandeira);
    }

    // Confere que amarelo sem motivo e verde sem prova sao recusados.
    [Fact]
    public void AmareloSemMotivoEVerdeSemProvaSaoRecusados()
    {
        var achado = new Achado("repo", "src/A.cs", 10, "regra", "descricao", 3, 3);

        var erroAmarelo = Assert.Throws<ArgumentException>(() =>
            achado.MarcarAmarelo("", DateTimeOffset.UtcNow.AddDays(1)));
        saida.WriteLine($"Caso 4 amarelo sem motivo recusado: {erroAmarelo.Message}");

        var erroVerde = Assert.Throws<ArgumentException>(() =>
            achado.MarcarVerde(""));
        saida.WriteLine($"Caso 5 verde sem prova recusado: {erroVerde.Message}");
    }
}