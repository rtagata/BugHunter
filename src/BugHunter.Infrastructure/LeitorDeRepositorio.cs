// Fase 2 - Passo 4
using BugHunter.Domain;

namespace BugHunter.Infrastructure;

// Leitor de repositorio varre a pasta do codigo e corta em trechos.
// Ignora pastas de lixo como bin, obj, .git e .vs, e arquivos que nao sao codigo.
// Nenhum arquivo precisa ser mapeado na mao: ele descobre tudo sozinho.
public sealed class LeitorDeRepositorio
{
    private static readonly string[] ExtensoesCodigo =
        [".cs", ".py", ".js", ".ts", ".java", ".go", ".md", ".json", ".yml", ".yaml"];

    private static readonly string[] PastasIgnoradas =
        ["bin", "obj", ".git", ".idea", ".vs", "node_modules"];

    private const int LinhasPorTrecho = 60;
    private const int Sobreposicao = 10;

    // Le todos os arquivos de codigo da pasta e devolve os trechos.
    public List<TrechoCodigo> Ler(string nomeRepositorio, string pastaRaiz)
    {
        var trechos = new List<TrechoCodigo>();

        foreach (var caminho in Directory.EnumerateFiles(
                     pastaRaiz, "*", SearchOption.AllDirectories))
        {
            var relativo = Path.GetRelativePath(pastaRaiz, caminho)
                .Replace('\\', '/');
            if (relativo.Split('/').Any(p => PastasIgnoradas.Contains(p)))
                continue;
            if (!ExtensoesCodigo.Contains(Path.GetExtension(caminho).ToLowerInvariant()))
                continue;

            var linhas = File.ReadAllLines(caminho);
            trechos.AddRange(Cortar(nomeRepositorio, relativo, linhas));
        }

        return trechos;
    }

    // Corta as linhas em trechos com sobreposicao, guardando inicio e fim.
    private static IEnumerable<TrechoCodigo> Cortar(
        string repositorio, string arquivo, string[] linhas)
    {
        if (linhas.Length == 0) yield break;

        for (var inicio = 0; inicio < linhas.Length; inicio += LinhasPorTrecho - Sobreposicao)
        {
            var fim = Math.Min(inicio + LinhasPorTrecho, linhas.Length);
            var texto = string.Join('\n', linhas[inicio..fim]);
            yield return new TrechoCodigo(
                repositorio, arquivo, inicio + 1, fim, texto);
            if (fim == linhas.Length) yield break;
        }
    }
}