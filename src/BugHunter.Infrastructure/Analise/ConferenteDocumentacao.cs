// Fase 3 - Passo 10
using System.Net.Http.Json;
using System.Text.Json;
using BugHunter.Domain;

namespace BugHunter.Infrastructure;

// Conferente de documentacao julga se o codigo obedece a regra escrita
// na base de conhecimento. Divergencia vira achado citando os dois
// lados: arquivo e linha do codigo, fonte da regra.
public sealed class ConferenteDocumentacao(HttpClient http)
{
    // Mesmo ponto de configuracao do juiz: modelo forte entra aqui.
    private const string ModeloJulgamento = "phi3:mini";

    // Confere o trecho contra a regra e devolve achado, ou nulo se obedecer.
    public async Task<Achado?> ConferirAsync(
        TrechoCodigo codigo, TrechoDocumento regra, CancellationToken ct = default)
    {
        var prompt = $$"""
            Voce e um conferente rigoroso. A regra abaixo e obrigatoria.
            O codigo obedece a regra? Responda somente com JSON:
            {"diverge": true, "descricao": "como o codigo quebra a regra",
             "gravidade": 4, "confianca": 4}
            Se obedecer, responda {"diverge": false}.
            <document>
            {{regra.Texto}}
            </document>
            <code>
            {{codigo.Texto}}
            </code>
            """;

        var resposta = await http.PostAsJsonAsync(
            "http://localhost:11434/api/generate",
            new
            {
                model = ModeloJulgamento,
                prompt,
                stream = false,
                options = new { temperature = 0, num_predict = 300 }
            }, ct);
        resposta.EnsureSuccessStatusCode();
        var corpo = await resposta.Content.ReadFromJsonAsync<RespostaModelo>(ct);
        var texto = corpo?.Response ?? string.Empty;

        var veredito = ExtrairJson(texto)
            ?? throw new InvalidOperationException(
                $"Conferente nao devolveu JSON. Saida crua: {texto}");

        if (!veredito.TryGetProperty("diverge", out var diverge) ||
            !diverge.GetBoolean())
            return null;

        var descricao = Texto(veredito, "descricao", "Codigo diverge da regra.");
        return new Achado(
            codigo.Repositorio,
            codigo.Arquivo,
            codigo.LinhaInicio,
            "divergencia-documentacao",
            $"{descricao} Regra citada: {regra.Fonte}.",
            Math.Clamp(Inteiro(veredito, "gravidade", 3), 1, 5),
            Math.Clamp(Inteiro(veredito, "confianca", 3), 1, 5));
    }

    // Extrai o primeiro objeto JSON completo da resposta.
    private static JsonElement? ExtrairJson(string texto)
    {
        var inicio = texto.IndexOf('{');
        var fim = texto.LastIndexOf('}');
        if (inicio < 0 || fim <= inicio) return null;
        try
        {
            return JsonDocument.Parse(texto[inicio..(fim + 1)]).RootElement.Clone();
        }
        catch (JsonException)
        {
            return null;
        }
    }

    // Le texto do veredito com valor padrao se faltar.
    private static string Texto(JsonElement e, string nome, string padrao) =>
        e.TryGetProperty(nome, out var v) && v.ValueKind == JsonValueKind.String
            ? v.GetString()! : padrao;

    // Le inteiro do veredito com valor padrao se faltar.
    private static int Inteiro(JsonElement e, string nome, int padrao) =>
        e.TryGetProperty(nome, out var v) && v.TryGetInt32(out var n)
            ? n : padrao;

    // Formato da resposta do Ollama.
    private sealed record RespostaModelo(string Response);
}