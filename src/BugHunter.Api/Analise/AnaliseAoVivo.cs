// Fase 7 - Passo 18
namespace BugHunter.Api;

// Analise ao vivo via SSE: cada etapa chega conforme acontece. Em
// producao cada evento nasce do pipeline real de varredura e julgamento.
public static class AnaliseAoVivo
{
    // Registra o endereco de streaming na aplicacao.
    public static void Registrar(WebApplication app)
    {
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
    }
}
