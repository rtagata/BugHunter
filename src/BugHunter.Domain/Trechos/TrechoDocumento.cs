// Fase 2 - Passo 6
namespace BugHunter.Domain;

// Trecho de documento e um pedaco de regra lido da base de conhecimento,
// com a fonte rastreavel para citar documento e codigo lado a lado.
public sealed record TrechoDocumento(
    string Fonte,
    string TipoFonte,
    string Texto);