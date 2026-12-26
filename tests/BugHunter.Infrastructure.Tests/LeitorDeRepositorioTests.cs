// Fase 2 - Passo 4
using BugHunter.Infrastructure;
using Xunit.Abstractions;

namespace BugHunter.Infrastructure.Tests;

// Teste do leitor com evidencia rotulada: monta uma pasta falsa,
// confere leitura, filtro de lixo e corte com linhas certas.
public sealed class LeitorDeRepositorioTests(ITestOutputHelper saida)
{
    // Confere que le codigo, ignora bin e corta arquivo grande.
    [Fact]
    public void LeCodigoIgnoraLixoECortaArquivoGrande()
    {
        var raiz = Directory.CreateDirectory(
            Path.Combine(Path.GetTempPath(), $"bughunter-teste-{Guid.NewGuid():N}"));
        try
        {
            Directory.CreateDirectory(Path.Combine(raiz.FullName, "src"));
            Directory.CreateDirectory(Path.Combine(raiz.FullName, "bin"));
            File.WriteAllText(Path.Combine(raiz.FullName, "src", "Conta.cs"),
                "public class Conta\n{\n    public decimal Saldo { get; set; }\n}");
            File.WriteAllText(Path.Combine(raiz.FullName, "bin", "Gerado.cs"),
                "public class Gerado { }");
            File.WriteAllText(Path.Combine(raiz.FullName, "foto.png"), "nao e codigo");
            File.WriteAllLines(Path.Combine(raiz.FullName, "src", "Grande.cs"),
                Enumerable.Range(1, 130).Select(i => $"// linha {i}"));

            var trechos = new LeitorDeRepositorio().Ler("repo-teste", raiz.FullName);

            foreach (var t in trechos)
                saida.WriteLine($"Trecho: {t.Arquivo} linhas {t.LinhaInicio}-{t.LinhaFim} digital={t.ImpressaoDigital}");

            Assert.Contains(trechos, t => t.Arquivo == "src/Conta.cs");
            Assert.DoesNotContain(trechos, t => t.Arquivo.Contains("bin"));
            Assert.DoesNotContain(trechos, t => t.Arquivo.EndsWith(".png"));

            var grande = trechos.Where(t => t.Arquivo == "src/Grande.cs").ToList();
            saida.WriteLine($"Caso arquivo grande: {grande.Count} trechos esperado=3");
            Assert.Equal(3, grande.Count);
            Assert.Equal(1, grande[0].LinhaInicio);
            Assert.Equal(130, grande[^1].LinhaFim);
        }
        finally
        {
            raiz.Delete(recursive: true);
        }
    }
}