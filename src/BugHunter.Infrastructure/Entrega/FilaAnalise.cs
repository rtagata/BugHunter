// Fase 7 - Passo 19
using System.Threading.Channels;

namespace BugHunter.Infrastructure;

// Fila de analise guarda repositorios esperando vez, para a ronda nao
// travar tudo de uma vez. Channel e a fila oficial do .NET.
public sealed class FilaAnalise
{
    private readonly Channel<string> _fila = Channel.CreateUnbounded<string>();

    // Coloca um repositorio na fila.
    public ValueTask EnfileirarAsync(string repositorio)
        => _fila.Writer.WriteAsync(repositorio);

    // Tira o proximo repositorio da fila, esperando se estiver vazia.
    public ValueTask<string> DesenfileirarAsync(CancellationToken ct = default)
        => _fila.Reader.ReadAsync(ct);

    // Quantos repositorios esperam na fila agora.
    public int Esperando => _fila.Reader.Count;
}