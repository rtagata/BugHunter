// Fase 3 - Passo 9
using System.Net.Http.Json;
using System.Text.Json;
using BugHunter.Domain;

namespace BugHunter.Infrastructure;

// Juiz de codigo faz duas passadas: varredura barata levanta suspeita e
// julgamento forte decide so no suspeito, com veredito estruturado.
// Achado de modelo nasce vermelho e com a confianca que ele declarou.
public sealed class JuizDeCodigo(HttpClient http)
{
    // Varredura: modelo barato e rapido, local e gratuito no estudo.
    private const string ModeloVarredura = "phi3:mini";

    // Julgamento: no estudo usa o mesmo phi3:mini local. Em producao,
    // este e o ponto onde entra o modelo forte, trocando so a
    // configuracao, sem mudar a logica. Exemplos:
    //   local forte:  "qwen2.5-coder:14b" ou "llama3.1:8b" no Ollama
    //   pago bom:     "claude-sonnet" ou "gpt-5" via API da empresa
    //
    // Exemplo de configuracao do modelo pago, fora do codigo:
    //   appsettings.json:
    //   {
    //     "Modelos": {
    //       "Varredura": "phi3:mini",
    //       "Julgamento": "claude-sonnet",
    //       "EnderecoJulgamento": "https://api.anthropic.com"
    //     }
    //   }
    //   variavel de ambiente com a chave, nunca no codigo:
    //   setx BUGHUNTER_CHAVE_JULGAMENTO "chave-da-empresa"
    //
    // O custo fica baixo porque o modelo pago nao le o repositorio
    // inteiro, so julga os trechos que a varredura separou.
    // Modelo de embedding, como o bge-m3, nao julga: ele so gera vetor.
    private const string ModeloJulgamento = "phi3:mini";

    // Varre o trecho e diz se ha suspeita de bug.
    public async Task<bool> TemSuspeitaAsync(
        TrechoCodigo trecho, CancellationToken ct = default)
    {
        var prompt = $"""
            Voce e um revisor de codigo sensivel a defeito.
            Procure: saldo ou valor sem validacao, dinheiro sem limite,
            excecao engolida, segredo no codigo, acesso sem autorizacao,
            divisao sem conferir zero, dado de outro usuario exposto.
            Na duvida, responda SIM. Quem absolve e o juiz, nao voce.
            Responda somente SIM ou NAO.
            O codigo abaixo tem algum desses problemas?
            <code>
            {trecho.Texto}
            </code>
            """;
        var resposta = await PerguntarAsync(ModeloVarredura, prompt, 5, ct);
        return resposta.Contains("SIM", StringComparison.OrdinalIgnoreCase);
    }

    // Julga o trecho suspeito e devolve achado, ou nulo se absolver.
    public async Task<Achado?> JulgarAsync(
        TrechoCodigo trecho, CancellationToken ct = default)
    {
        var prompt = $$"""
            Voce e um juiz de codigo rigoroso. Analise o codigo e responda
            somente com JSON neste formato exato:
            {"bug": true, "regra": "nome-curto", "descricao": "o problema",
             "gravidade": 4, "confianca": 4, "linha": 1}
            Se nao houver bug, responda {"bug": false}.
            <code>
            {{trecho.Texto}}
            </code>
            """;
        var resposta = await PerguntarAsync(ModeloJulgamento, prompt, 300, ct);
        var veredito = ExtrairJson(resposta)
            ?? throw new InvalidOperationException(
                $"Juiz nao devolveu JSON. Saida crua: {resposta}");

        if (!veredito.TryGetProperty("bug", out var bug) || !bug.GetBoolean())
            return null;

        return new Achado(
            trecho.Repositorio,
            trecho.Arquivo,
            trecho.LinhaInicio + Math.Max(0, Inteiro(veredito, "linha", 1) - 1),
            Texto(veredito, "regra", "bug-modelo"),
            Texto(veredito, "descricao", "Bug apontado pelo modelo."),
            Math.Clamp(Inteiro(veredito, "gravidade", 3), 1, 5),
            Math.Clamp(Inteiro(veredito, "confianca", 3), 1, 5));
    }

    // Pergunta ao modelo local com saida limitada e temperatura zero.
    private async Task<string> PerguntarAsync(
        string modelo, string prompt, int maximoTokens, CancellationToken ct)
    {
        var resposta = await http.PostAsJsonAsync(
            "http://localhost:11434/api/generate",
            new
            {
                model = modelo,
                prompt,
                stream = false,
                options = new { temperature = 0, num_predict = maximoTokens }
            }, ct);
        resposta.EnsureSuccessStatusCode();
        var corpo = await resposta.Content
            .ReadFromJsonAsync<RespostaModelo>(ct);
        return corpo?.Response ?? string.Empty;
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