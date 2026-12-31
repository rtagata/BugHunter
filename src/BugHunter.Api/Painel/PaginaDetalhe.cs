// Passo 21
using BugHunter.Domain;

namespace BugHunter.Api;

// Pagina de detalhe do achado: codigo como era, como vai ficar e
// botoes de aprovar ou reprovar a correcao sugerida.
public static class PaginaDetalhe
{
    // Monta o HTML do detalhe com antes e depois lado a lado.
    public static string Montar(Achado a, string antes, string depois)
    {
        return $$"""
            <!DOCTYPE html>
            <html lang="pt-BR"><head><meta charset="utf-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <title>BugHunter — {{a.Regra}}</title>
            <style>{{Estilo.Css}}</style></head><body>
            <div class="wrap">
              <h1>Bug<span>Hunter</span> — {{a.Regra}}</h1>
              <p class="sub">{{a.Repositorio}} · {{a.Arquivo}}:{{a.Linha}} · {{a.Descricao}}
              Gravidade {{a.Gravidade}}, confiança {{a.Confianca}}.</p>
              <div class="diff">
                <div class="lado antes"><h2>Como era</h2><pre>{{antes}}</pre></div>
                <div class="lado depois"><h2>Como vai ficar</h2><pre>{{depois}}</pre></div>
              </div>
              <div class="acoes">
                <form method="post" action="/triagem/{{a.ImpressaoDigital}}/aprovar">
                  <button class="aprovar" type="submit">Aprovar correção</button>
                </form>
                <form method="post" action="/triagem/{{a.ImpressaoDigital}}/reprovar">
                  <button class="reprovar" type="submit">Reprovar, amarelo</button>
                </form>
              </div>
              <p style="margin-top:20px"><a href="/">Voltar para a fila</a></p>
            </div>
            </body></html>
            """;
    }
}
