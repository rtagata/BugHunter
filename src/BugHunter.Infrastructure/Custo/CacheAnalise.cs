// Fase 6 - Passo 15
namespace BugHunter.Infrastructure;

// Cache de analise guarda resultado por repositorio, revisao e usuario.
// Isolado: nunca serve resultado de outro usuario nem de codigo velho.
public sealed class CacheAnalise
{
    private readonly Dictionary<string, string> _guardado = new();

    // Guarda o resultado da analise com a chave isolada.
    public void Guardar(string repositorio, string revisao, string usuario, string resultado)
    {
        _guardado[Chave(repositorio, revisao, usuario)] = resultado;
    }

    // Busca o resultado guardado, ou nulo se nao houver.
    public string? Buscar(string repositorio, string revisao, string usuario)
    {
        return _guardado.TryGetValue(Chave(repositorio, revisao, usuario), out var resultado)
            ? resultado
            : null;
    }

    // Monta a chave isolada da analise.
    private static string Chave(string repositorio, string revisao, string usuario)
        => $"{repositorio}|{revisao}|{usuario}";
}