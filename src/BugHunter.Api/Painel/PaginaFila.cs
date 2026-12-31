// Fase 7 - Passo 17
using BugHunter.Domain;

namespace BugHunter.Api;

// Pagina da fila: contagem por bandeira e tabela de achados com
// caminho para o detalhe de cada correcao.
public static class PaginaFila
{
    // Monta o HTML da fila a partir dos achados atuais.
    public static string Montar(List<Achado> achados)
    {
        var linhas = string.Join("", achados.Select(a => $"""
            <tr>
              <td><span class="bandeira {a.Bandeira.ToString().ToLower()}"></span></td>
              <td class="repo">{a.Repositorio}</td>
              <td class="mono">{a.Arquivo}:{a.Linha}</td>
              <td><span class="regra">{a.Regra}</span></td>
              <td>{a.Descricao}</td>
              <td><span class="gravidade g{a.Gravidade}">{a.Gravidade}</span></td>
              <td>{a.Confianca}</td>
              <td><a class="ver" href="/achado/{a.ImpressaoDigital}">Ver correção</a></td>
            </tr>
            """));

        return $$"""
            <!DOCTYPE html>
            <html lang="pt-BR"><head><meta charset="utf-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <title>BugHunter</title>
            <style>{{Estilo.Css}}</style></head><body>
            <div class="wrap">
              <h1>Bug<span>Hunter</span></h1>
              <p class="sub">Ele varre seus repositórios, encontra os defeitos e só corrige com a sua aprovação — verde apenas com prova de teste.</p>
              <div class="cartoes">
                <div class="cartao vermelho">
                  <div class="numero">{{achados.Count(a => a.Bandeira == Bandeira.Vermelho)}}</div>
                  <div class="rotulo">Não analisados</div>
                </div>
                <div class="cartao amarelo">
                  <div class="numero">{{achados.Count(a => a.Bandeira == Bandeira.Amarelo)}}</div>
                  <div class="rotulo">Warning, não atuar</div>
                </div>
                <div class="cartao verde">
                  <div class="numero">{{achados.Count(a => a.Bandeira == Bandeira.Verde)}}</div>
                  <div class="rotulo">Corrigidos com prova</div>
                </div>
              </div>
              <table>
                <tr><th></th><th>Repositório</th><th>Arquivo</th><th>Regra</th>
                <th>Descrição</th><th>Gravidade</th><th>Confiança</th><th>Triagem</th></tr>
                {{linhas}}
              </table>
              <footer>Modelo local, custo zero. Nenhuma correção sem aprovação humana.</footer>
            </div>
            </body></html>
            """;
    }
}
