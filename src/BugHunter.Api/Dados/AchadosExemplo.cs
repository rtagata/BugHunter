// Passo 21
using BugHunter.Domain;

namespace BugHunter.Api;

// Achados e correcoes de exemplo para o painel existir. Em producao
// vem do banco, com a correcao sugerida gerada pelo modelo julgador.
public static class AchadosExemplo
{
    // Fila de achados de exemplo.
    public static List<Achado> Achados { get; } =
    [
        new("BugHunter-Alvo-DotNet-Pagamentos", "src/Conta.cs", 12,
            "saldo-negativo", "Transferência sem conferir o saldo.", 5, 4),
        new("BugHunter-Alvo-DotNet-CalculoFinanceiro", "src/Juros.cs", 8,
            "dinheiro-double", "Dinheiro em double deveria ser decimal.", 4, 5),
        new("BugHunter-Alvo-DotNet-ApiSeguranca", "src/AdminController.cs", 20,
            "endpoint-sem-autorizacao", "Endpoint administrativo sem autorização.", 5, 5)
    ];

    // Correcao sugerida de cada achado: como era e como vai ficar.
    public static Dictionary<string, (string Antes, string Depois)> Correcoes { get; } = new()
    {
        ["saldo-negativo"] = (
            "public void Sacar(decimal valor)\n{\n    Saldo -= valor;\n}",
            "public void Sacar(decimal valor)\n{\n    if (valor > Saldo)\n        throw new InvalidOperationException(\"Saldo insuficiente.\");\n    Saldo -= valor;\n}"),
        ["dinheiro-double"] = (
            "private double saldo;\npublic double CalcularJuros(double taxa)\n    => saldo * taxa;",
            "private decimal saldo;\npublic decimal CalcularJuros(decimal taxa)\n    => saldo * taxa;"),
        ["endpoint-sem-autorizacao"] = (
            "[HttpGet(\"admin/usuarios\")]\npublic IActionResult ListarUsuarios()\n    => Ok(_repo.Todos());",
            "[Authorize(Roles = \"administrador\")]\n[HttpGet(\"admin/usuarios\")]\npublic IActionResult ListarUsuarios()\n    => Ok(_repo.Todos());")
    };
}
