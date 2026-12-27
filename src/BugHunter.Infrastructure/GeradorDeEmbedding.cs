// Fase 2 - Passo 5
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace BugHunter.Infrastructure;

// Gerador de embedding transforma texto em vetor de significado
// usando o modelo local bge-m3 servido pelo Ollama.
public sealed class GeradorDeEmbedding(HttpClient http)
{
    // Gera o vetor de um texto, com 1024 numeros.
    public async Task<float[]> GerarAsync(string texto, CancellationToken ct = default)
    {
        var resposta = await http.PostAsJsonAsync(
            "http://localhost:11434/api/embed",
            new { model = "bge-m3", input = texto }, ct);
        resposta.EnsureSuccessStatusCode();

        var corpo = await resposta.Content
            .ReadFromJsonAsync<RespostaEmbedding>(ct);
        return corpo?.Embeddings.FirstOrDefault()
               ?? throw new InvalidOperationException("Ollama nao devolveu embedding.");
    }

    // Formato da resposta do Ollama para embedding.
    private sealed record RespostaEmbedding(
        [property: JsonPropertyName("embeddings")] List<float[]> Embeddings);
}