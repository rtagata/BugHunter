// Fase 7 - Passo 17
using BugHunter.Api;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Fila de achados por bandeira.
app.MapGet("/", () =>
    Results.Content(PaginaFila.Montar(AchadosExemplo.Achados), "text/html"));

// Detalhe do achado com antes e depois da correcao.
app.MapGet("/achado/{digital}", (string digital) =>
{
    var achado = AchadosExemplo.Achados
        .FirstOrDefault(a => a.ImpressaoDigital == digital);
    if (achado is null) return Results.NotFound();
    var (antes, depois) = AchadosExemplo.Correcoes[achado.Regra];
    return Results.Content(
        PaginaDetalhe.Montar(achado, antes, depois), "text/html");
});

RotasTriagem.Registrar(app);
AnaliseAoVivo.Registrar(app);

app.Run("http://localhost:5300");
