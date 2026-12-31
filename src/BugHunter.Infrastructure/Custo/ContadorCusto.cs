// Fase 6 - Passo 15
namespace BugHunter.Infrastructure;

// Contador de custo anota cada chamada de modelo: tokens de entrada,
// tokens de saida e custo. Modelo local custa zero; a conta fica pronta
// para modelo pago, onde saida custa mais que entrada.
public sealed class ContadorCusto
{
    public int Chamadas { get; private set; }
    public long TokensEntrada { get; private set; }
    public long TokensSaida { get; private set; }
    public decimal CustoTotal { get; private set; }

    // Registra uma chamada com preco por mil tokens.
    public void Registrar(int tokensEntrada, int tokensSaida,
        decimal precoMilEntrada, decimal precoMilSaida)
    {
        Chamadas++;
        TokensEntrada += tokensEntrada;
        TokensSaida += tokensSaida;
        CustoTotal += tokensEntrada / 1000m * precoMilEntrada
                      + tokensSaida / 1000m * precoMilSaida;
    }
}