// Fase 7 - Passo 17
using BugHunter.Domain;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Achados de exemplo para o painel existir; em produção vem do banco.
var achados = new List<Achado>
{
    new("BugHunter-Alvo-DotNet-Pagamentos", "src/Conta.cs", 12,
        "saldo-negativo", "Transferência sem conferir o saldo.", 5, 4),
    new("BugHunter-Alvo-DotNet-CalculoFinanceiro", "src/Juros.cs", 8,
        "dinheiro-double", "Dinheiro em double deveria ser decimal.", 4, 5),
    new("BugHunter-Alvo-DotNet-ApiSeguranca", "src/AdminController.cs", 20,
        "endpoint-sem-autorizacao", "Endpoint administrativo sem autorização.", 5, 5)
};
achados[1].MarcarAmarelo("Risco aceito até a próxima entrega.",
    DateTimeOffset.UtcNow.AddDays(30));

// Painel: fila de achados por bandeira, servida pela própria API.
app.MapGet("/", () =>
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
        </tr>
        """));

    var html = $$"""
        <!DOCTYPE html>
        <html lang="pt-BR"><head><meta charset="utf-8">
        <meta name="viewport" content="width=device-width, initial-scale=1">
        <title>BugHunter</title>
        <style>
          * { box-sizing: border-box; margin: 0; }
          body { font-family: 'Segoe UI', system-ui, sans-serif;
                 background: #0f1115; color: #e6e8ec; padding: 40px 24px; }
          .wrap { max-width: 1100px; margin: 0 auto; }
          header { display: flex; align-items: baseline; gap: 14px;
                   margin-bottom: 8px; }
          h1 { font-size: 34px; letter-spacing: -0.5px; }
          h1 span { color: #f5b301; }
          .sub { color: #9aa3b2; margin-bottom: 28px; }
          .cartoes { display: grid; grid-template-columns: repeat(3, 1fr);
                     gap: 16px; margin-bottom: 28px; }
          .cartao { background: #171a21; border: 1px solid #242936;
                    border-radius: 14px; padding: 20px; }
          .cartao .numero { font-size: 36px; font-weight: 700; }
          .cartao .rotulo { color: #9aa3b2; margin-top: 4px; }
          .cartao.vermelho { border-top: 3px solid #e5484d; }
          .cartao.amarelo { border-top: 3px solid #f5b301; }
          .cartao.verde { border-top: 3px solid #30a46c; }
          table { width: 100%; border-collapse: collapse; background: #171a21;
                  border: 1px solid #242936; border-radius: 14px;
                  overflow: hidden; }
          th { text-align: left; color: #9aa3b2; font-weight: 600;
               font-size: 13px; text-transform: uppercase;
               letter-spacing: 0.6px; padding: 14px 16px;
               border-bottom: 1px solid #242936; }
          td { padding: 14px 16px; border-bottom: 1px solid #1e222c;
               vertical-align: middle; }
          tr:last-child td { border-bottom: none; }
          tr:hover td { background: #1b1f28; }
          .bandeira { display: inline-block; width: 12px; height: 12px;
                      border-radius: 50%; }
          .bandeira.vermelho { background: #e5484d; }
          .bandeira.amarelo { background: #f5b301; }
          .bandeira.verde { background: #30a46c; }
          .repo { font-weight: 600; }
          .mono { font-family: Consolas, monospace; color: #9aa3b2;
                  font-size: 14px; }
          .regra { background: #242936; border-radius: 999px;
                   padding: 3px 10px; font-size: 13px;
                   font-family: Consolas, monospace; }
          .gravidade { display: inline-block; min-width: 26px;
                       text-align: center; border-radius: 8px;
                       padding: 2px 0; font-weight: 700; }
          .g5, .g4 { background: #e5484d; color: #fff; }
          .g3 { background: #f5b301; color: #111; }
          .g2, .g1 { background: #242936; color: #e6e8ec; }
          footer { color: #6b7280; margin-top: 20px; font-size: 13px; }
        </style></head><body>
        <div class="wrap">
          <header><h1>Bug<span>Hunter</span></h1></header>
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
            <th>Descrição</th><th>Gravidade</th><th>Confiança</th></tr>
            {{linhas}}
          </table>
          <footer>Modelo local, custo zero. Nenhuma correção sem aprovação humana.</footer>
        </div>
        </body></html>
        """;

    return Results.Content(html, "text/html");
});

// Fase 7 - Passo 18
// Análise ao vivo via SSE: cada etapa chega conforme acontece.
app.MapGet("/analise-ao-vivo", async (HttpContext contexto) =>
{
    contexto.Response.Headers.ContentType = "text/event-stream";
    contexto.Response.Headers.CacheControl = "no-cache";

    var etapas = new[]
    {
        "Lendo repositório BugHunter-Alvo-DotNet-Pagamentos...",
        "Regra determinística: dinheiro-double em src/Juros.cs:8",
        "Modelo barato varrendo trechos...",
        "Suspeita levantada em src/Conta.cs, chamando o juiz...",
        "Juiz confirmou: saldo-negativo, gravidade 5, confiança 4",
        "Achado nascendo vermelho na fila.",
        "Análise concluída: 2 achados novos."
    };

    foreach (var etapa in etapas)
    {
        await contexto.Response.WriteAsync($"data: {etapa}\n\n");
        await contexto.Response.Body.FlushAsync();
        await Task.Delay(900);
    }
});

app.Run("http://localhost:5300");