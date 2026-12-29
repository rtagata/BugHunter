// Fase 2 - Passo 6
using BugHunter.Infrastructure;
using Xunit.Abstractions;

namespace BugHunter.Infrastructure.Tests;

// Teste do extrator com evidencia rotulada: le a base de conhecimento
// real do repositorio e confere os cinco formatos com a regra dentro.
public sealed class ExtratorDeDocumentosTests(ITestOutputHelper saida)
{
    // Confere que os cinco formatos sao lidos com a regra esperada.
    [Fact]
    public void LeCincoFormatosDaBase()
    {
        var raiz = LocalizarRaizDoRepositorio();
        var trechos = new ExtratorDeDocumentos()
            .LerBase(Path.Combine(raiz, "base-conhecimento"));

        foreach (var t in trechos)
            saida.WriteLine($"Fonte: {t.Fonte} tipo={t.TipoFonte} texto={t.Texto[..Math.Min(80, t.Texto.Length)]}");

        Assert.Equal(5, trechos.Count);
        Assert.Contains(trechos, t => t.Texto.Contains("saldo"));
        Assert.Contains(trechos, t => t.Texto.Contains("decimal"));
        Assert.Contains(trechos, t => t.Texto.Contains("proprio usuario"));
        Assert.Contains(trechos, t => t.Texto.Contains("1000"));
        Assert.Contains(trechos, t => t.Texto.Contains("hash"));
        saida.WriteLine("Caso base completa: 5 fontes lidas com a regra dentro");
    }

    // Sobe as pastas ate achar a raiz com a base de conhecimento.
    private static string LocalizarRaizDoRepositorio()
    {
        var pasta = new DirectoryInfo(AppContext.BaseDirectory);
        while (pasta is not null &&
               !Directory.Exists(Path.Combine(pasta.FullName, "base-conhecimento")))
            pasta = pasta.Parent;
        return pasta?.FullName
               ?? throw new DirectoryNotFoundException("base-conhecimento nao encontrada");
    }
}