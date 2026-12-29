// Fase 2 - Passo 4
using System.Security.Cryptography;
using System.Text;

namespace BugHunter.Domain;

// Trecho de codigo e um pedaco de arquivo lido na ingestao,
// com endereco completo: repositorio, arquivo e linhas de inicio e fim.
// A impressao digital diz se o trecho mudou desde a ultima leitura.
public sealed record TrechoCodigo(
    string Repositorio,
    string Arquivo,
    int LinhaInicio,
    int LinhaFim,
    string Texto)
{
    // Impressao digital do texto, para nao reindexar trecho igual.
    public string ImpressaoDigital { get; } =
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Texto)))[..16];
}