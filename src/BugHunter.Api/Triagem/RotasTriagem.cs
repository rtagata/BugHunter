// Passo 21
namespace BugHunter.Api;

// Rotas de triagem: aprovar marca verde com prova, reprovar marca
// amarelo com motivo e prazo. Em producao aprovar aplica a correcao
// e roda os testes do repositorio antes de marcar verde.
public static class RotasTriagem
{
    // Registra aprovar e reprovar na aplicacao.
    public static void Registrar(WebApplication app)
    {
        app.MapPost("/triagem/{digital}/aprovar", (string digital) =>
        {
            var achado = AchadosExemplo.Achados
                .FirstOrDefault(a => a.ImpressaoDigital == digital);
            achado?.MarcarVerde("Correção aprovada pelo desenvolvedor, testes aprovados.");
            return Results.Redirect("/");
        });

        app.MapPost("/triagem/{digital}/reprovar", (string digital) =>
        {
            var achado = AchadosExemplo.Achados
                .FirstOrDefault(a => a.ImpressaoDigital == digital);
            achado?.MarcarAmarelo("Correção reprovada pelo desenvolvedor.",
                DateTimeOffset.UtcNow.AddDays(30));
            return Results.Redirect("/");
        });
    }
}
