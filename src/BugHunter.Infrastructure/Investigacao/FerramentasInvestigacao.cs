// Fase 3 - Passo 8
using BugHunter.Domain;

namespace BugHunter.Infrastructure;

// Ferramentas de investigacao sao as maos do modelo: buscar codigo por
// significado, ler o arquivo ao redor e rodar a regra deterministica.
// Somente leitura, nenhuma ferramenta altera codigo.
public sealed class FerramentasInvestigacao(
    IndiceVetorial indice,
    AnalisadorDeterministico analisador)
{
    // Busca trechos de codigo pelo significado da pergunta.
    public async Task<List<string>> BuscarCodigoAsync(
        string pergunta, CancellationToken ct = default)
    {
        var resultados = await indice.BuscarAsync(pergunta, limite: 5, ct);
        return resultados
            .Select(r => $"{r.Trecho.Arquivo} linhas {r.Trecho.LinhaInicio}-{r.Trecho.LinhaFim} nota={r.Nota:F4}\n{r.Trecho.Texto}")
            .ToList();
    }

    // Le um arquivo do repositorio com numeros de linha para citar.
    public string LerArquivo(string pastaRaiz, string arquivoRelativo)
    {
        var caminho = Path.Combine(pastaRaiz, arquivoRelativo);
        var linhas = File.ReadAllLines(caminho);
        return string.Join('\n',
            linhas.Select((linha, i) => $"{i + 1}: {linha}"));
    }

    // Roda as regras deterministicas num arquivo e devolve os achados.
    public List<Achado> AnalisarArquivo(
        string repositorio, string pastaRaiz, string arquivoRelativo)
    {
        var codigo = File.ReadAllText(Path.Combine(pastaRaiz, arquivoRelativo));
        return analisador.Analisar(repositorio, arquivoRelativo, codigo);
    }
}