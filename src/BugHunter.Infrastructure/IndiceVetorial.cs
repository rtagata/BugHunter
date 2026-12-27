// Fase 2 - Passo 5
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using BugHunter.Domain;

namespace BugHunter.Infrastructure;

// Indice vetorial guarda os trechos no Qdrant com vetor e endereco,
// e busca os trechos de significado mais proximo de uma pergunta.
public sealed class IndiceVetorial(HttpClient http, GeradorDeEmbedding gerador)
{
    private const string Colecao = "bughunter-trechos";
    private const string Base = "http://localhost:6333";

    // Cria a colecao se ainda nao existir, vetor de 1024 com cosseno.
    public async Task GarantirColecaoAsync(CancellationToken ct = default)
    {
        var existe = await http.GetAsync($"{Base}/collections/{Colecao}", ct);
        if (existe.IsSuccessStatusCode) return;

        var criar = await http.PutAsJsonAsync($"{Base}/collections/{Colecao}",
            new { vectors = new { size = 1024, distance = "Cosine" } }, ct);
        criar.EnsureSuccessStatusCode();
    }

    // Indexa um trecho: gera o vetor e guarda com o endereco completo.
    public async Task IndexarAsync(TrechoCodigo trecho, CancellationToken ct = default)
    {
        var vetor = await gerador.GerarAsync(trecho.Texto, ct);
        var ponto = new
        {
            points = new[]
            {
                new
                {
                    id = IdDoTrecho(trecho),
                    vector = vetor,
                    payload = new
                    {
                        repositorio = trecho.Repositorio,
                        arquivo = trecho.Arquivo,
                        linhaInicio = trecho.LinhaInicio,
                        linhaFim = trecho.LinhaFim,
                        texto = trecho.Texto,
                        digital = trecho.ImpressaoDigital
                    }
                }
            }
        };

        var resposta = await http.PutAsJsonAsync(
            $"{Base}/collections/{Colecao}/points?wait=true", ponto, ct);
        resposta.EnsureSuccessStatusCode();
    }

    // Busca os trechos mais proximos da pergunta, com nota de proximidade.
    public async Task<List<(TrechoCodigo Trecho, double Nota)>> BuscarAsync(
        string pergunta, int limite = 3, CancellationToken ct = default)
    {
        var vetor = await gerador.GerarAsync(pergunta, ct);
        var resposta = await http.PostAsJsonAsync(
            $"{Base}/collections/{Colecao}/points/search",
            new { vector = vetor, limit = limite, with_payload = true }, ct);
        resposta.EnsureSuccessStatusCode();

        using var documento = JsonDocument.Parse(
            await resposta.Content.ReadAsStringAsync(ct));
        var resultados = new List<(TrechoCodigo, double)>();

        foreach (var item in documento.RootElement
                     .GetProperty("result").EnumerateArray())
        {
            var carga = item.GetProperty("payload");
            var trecho = new TrechoCodigo(
                carga.GetProperty("repositorio").GetString()!,
                carga.GetProperty("arquivo").GetString()!,
                carga.GetProperty("linhaInicio").GetInt32(),
                carga.GetProperty("linhaFim").GetInt32(),
                carga.GetProperty("texto").GetString()!);
            resultados.Add((trecho, item.GetProperty("score").GetDouble()));
        }

        return resultados;
    }

    // Id estavel do ponto, derivado da digital do trecho.
    private static string IdDoTrecho(TrechoCodigo trecho)
    {
        var hash = MD5.HashData(Encoding.UTF8.GetBytes(
            $"{trecho.Repositorio}|{trecho.Arquivo}|{trecho.LinhaInicio}|{trecho.ImpressaoDigital}"));
        return new Guid(hash).ToString();
    }
}