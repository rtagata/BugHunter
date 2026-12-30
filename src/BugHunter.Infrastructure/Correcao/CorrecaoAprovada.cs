// Fase 5 - Passo 14
using BugHunter.Domain;

namespace BugHunter.Infrastructure;

// Correcao aprovada aplica a correcao somente com aprovacao do
// desenvolvedor, roda os testes e marca verde apenas com prova.
// Sem aprovacao nada e aplicado; teste reprovado mantem vermelho.
public sealed class CorrecaoAprovada
{
    // Aplica a correcao aprovada e decide a bandeira pela prova.
    public async Task<string> AplicarAsync(
        Achado achado,
        bool aprovadoPeloDesenvolvedor,
        Func<Task> aplicarCorrecao,
        Func<Task<bool>> rodarTestes)
    {
        if (!aprovadoPeloDesenvolvedor)
            return "Sem aprovacao: nada foi aplicado, achado segue vermelho.";

        await aplicarCorrecao();
        var testesPassaram = await rodarTestes();

        if (!testesPassaram)
            return "Correcao aplicada, mas teste reprovado: achado segue vermelho.";

        achado.MarcarVerde("Correcao aplicada e testes aprovados.");
        return "Correcao aplicada e provada: achado verde.";
    }
}