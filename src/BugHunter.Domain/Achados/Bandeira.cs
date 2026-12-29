// Fase 1 - Passo 1
namespace BugHunter.Domain;

// Bandeira de triagem do achado, decidida somente pelo desenvolvedor.
// Vermelho: nao analisado. Amarelo: nao vou atuar, com motivo e prazo.
// Verde: corrigido com prova. A IA nunca muda a bandeira sozinha.
public enum Bandeira
{
    Vermelho,
    Amarelo,
    Verde
}