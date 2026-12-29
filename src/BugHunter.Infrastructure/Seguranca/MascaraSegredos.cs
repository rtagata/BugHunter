// Fase 4 - Passo 12
using System.Text.RegularExpressions;

namespace BugHunter.Infrastructure;

// Mascara de segredos apaga senha, token, CPF e cartao do texto antes
// de indexar ou chamar modelo. Segredo mascarado nunca vaza.
public static partial class MascaraSegredos
{
    // Mascara os segredos conhecidos do texto.
    public static string Mascarar(string texto)
    {
        texto = SenhaAtribuida().Replace(texto, "$1***");
        texto = TokenLongo().Replace(texto, "***");
        texto = Cpf().Replace(texto, "***.***.***-**");
        texto = Cartao().Replace(texto, "**** **** **** ****");
        return texto;
    }

    // Senha, token ou chave recebendo valor.
    [GeneratedRegex(@"(?i)(senha|password|token|apikey|secret)\s*[:=]\s*""?[^""\s;]+")]
    private static partial Regex SenhaAtribuida();

    // Sequencia longa de token, 32 ou mais caracteres.
    [GeneratedRegex(@"\b[A-Za-z0-9_\-]{32,}\b")]
    private static partial Regex TokenLongo();

    // CPF formatado.
    [GeneratedRegex(@"\b\d{3}\.\d{3}\.\d{3}-\d{2}\b")]
    private static partial Regex Cpf();

    // Cartao formatado em quatro grupos.
    [GeneratedRegex(@"\b\d{4}[ -]\d{4}[ -]\d{4}[ -]\d{4}\b")]
    private static partial Regex Cartao();
}