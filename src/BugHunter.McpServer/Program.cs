// Fase 3 - Passo 8
using System.ComponentModel;
using BugHunter.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;

// Servidor MCP do BugHunter: expoe as ferramentas de investigacao
// para o modelo confirmar suspeita antes de julgar.
var builder = Host.CreateApplicationBuilder(args);

// Log vai para stderr, porque stdout e o canal do protocolo MCP.
builder.Logging.AddConsole(opcoes =>
{
    opcoes.LogToStandardErrorThreshold = LogLevel.Trace;
});

builder.Services.AddSingleton(new HttpClient { Timeout = TimeSpan.FromMinutes(5) });
builder.Services.AddSingleton<GeradorDeEmbedding>();
builder.Services.AddSingleton<IndiceVetorial>();
builder.Services.AddSingleton<AnalisadorDeterministico>();
builder.Services.AddSingleton<FerramentasInvestigacao>();

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<FerramentasMcp>();

await builder.Build().RunAsync();

// Ferramentas MCP expostas ao modelo, somente leitura.
[McpServerToolType]
public sealed class FerramentasMcp(FerramentasInvestigacao ferramentas)
{
    // Busca codigo por significado no indice vetorial.
    [McpServerTool, Description("Busca trechos de codigo pelo significado da pergunta.")]
    public Task<List<string>> BuscarCodigo(string pergunta) =>
        ferramentas.BuscarCodigoAsync(pergunta);

    // Le um arquivo do repositorio com numeros de linha.
    [McpServerTool, Description("Le um arquivo do repositorio com numeros de linha.")]
    public string LerArquivo(string pastaRaiz, string arquivoRelativo) =>
        ferramentas.LerArquivo(pastaRaiz, arquivoRelativo);
}