// Fase 6 - Passo 16
namespace BugHunter.Infrastructure;

// Avaliador de gabarito mede precisao e cobertura dos achados contra os
// defeitos conhecidos dos repositorios de validacao.
// Precisao baixa e falso positivo; cobertura baixa e defeito escapando.
public sealed class AvaliadorGabarito
{
    // Compara achados com gabarito e devolve precisao e cobertura.
    public (double Precisao, double Cobertura, int Acertos) Avaliar(
        IEnumerable<string> achados, IEnumerable<string> gabarito)
    {
        var listaAchados = achados.ToHashSet();
        var listaGabarito = gabarito.ToHashSet();
        var acertos = listaAchados.Intersect(listaGabarito).Count();

        var precisao = listaAchados.Count == 0
            ? 0
            : (double)acertos / listaAchados.Count;
        var cobertura = listaGabarito.Count == 0
            ? 0
            : (double)acertos / listaGabarito.Count;

        return (precisao, cobertura, acertos);
    }
}