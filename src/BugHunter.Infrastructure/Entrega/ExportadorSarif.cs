// Fase 7 - Passo 19
using System.Text.Json;
using BugHunter.Domain;

namespace BugHunter.Infrastructure;

// Exportador SARIF gera o relatorio padrao de analise que GitHub e
// Azure DevOps leem, com regra, arquivo, linha e mensagem do achado.
public sealed class ExportadorSarif
{
    // Exporta os achados como documento SARIF 2.1.0 em JSON.
    public string Exportar(IEnumerable<Achado> achados)
    {
        var resultados = achados.Select(a => new
        {
            ruleId = a.Regra,
            level = a.Gravidade >= 4 ? "error" : "warning",
            message = new { text = a.Descricao },
            locations = new[]
            {
                new
                {
                    physicalLocation = new
                    {
                        artifactLocation = new { uri = a.Arquivo },
                        region = new { startLine = a.Linha }
                    }
                }
            }
        });

        var documento = new
        {
            version = "2.1.0",
            runs = new[]
            {
                new
                {
                    tool = new
                    {
                        driver = new { name = "BugHunter", version = "1.0.0" }
                    },
                    results = resultados
                }
            }
        };

        return JsonSerializer.Serialize(documento,
            new JsonSerializerOptions { WriteIndented = true });
    }
}