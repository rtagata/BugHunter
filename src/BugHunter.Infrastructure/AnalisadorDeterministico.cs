// Fase 3 - Passo 7
using BugHunter.Domain;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BugHunter.Infrastructure;

// Analisador deterministico usa o Roslyn para achar problema com resposta
// certa, sem modelo de IA: dinheiro em double, segredo no codigo e
// excecao engolida. Cada achado nasce vermelho com arquivo e linha.
public sealed class AnalisadorDeterministico
{
    // Nomes que indicam dinheiro quando o tipo e double ou float.
    private static readonly string[] NomesDinheiro =
        ["saldo", "valor", "preco", "taxa", "limite", "juros", "total"];

    // Nomes que indicam segredo quando recebem texto fixo no codigo.
    private static readonly string[] NomesSegredo =
        ["senha", "password", "segredo", "secret", "apikey", "token"];

    // Analisa um arquivo C# e devolve os achados das regras certas.
    public List<Achado> Analisar(string repositorio, string arquivo, string codigo)
    {
        var arvore = CSharpSyntaxTree.ParseText(codigo);
        var raiz = arvore.GetRoot();
        var achados = new List<Achado>();

        foreach (var variavel in raiz.DescendantNodes()
                     .OfType<VariableDeclaratorSyntax>())
        {
            var nome = variavel.Identifier.Text;
            var linha = LinhaDe(variavel);
            var tipo = (variavel.Parent as VariableDeclarationSyntax)?.Type.ToString();

            if ((tipo is "double" or "float") &&
                NomesDinheiro.Any(n => nome.Contains(n, StringComparison.OrdinalIgnoreCase)))
                achados.Add(Novo(repositorio, arquivo, linha, "dinheiro-double",
                    $"Dinheiro em {tipo}: '{nome}' deveria ser decimal.", 4));

            if (NomesSegredo.Any(n => nome.Contains(n, StringComparison.OrdinalIgnoreCase)) &&
                variavel.Initializer?.Value is LiteralExpressionSyntax)
                achados.Add(Novo(repositorio, arquivo, linha, "segredo-no-codigo",
                    $"Segredo fixo no codigo: '{nome}' deveria vir de configuracao.", 5));
        }

        foreach (var captura in raiz.DescendantNodes().OfType<CatchClauseSyntax>())
        {
            if (captura.Block.Statements.Count == 0)
                achados.Add(Novo(repositorio, arquivo, LinhaDe(captura),
                    "excecao-engolida",
                    "Catch vazio engole o erro e finge que deu tudo certo.", 4));
        }

        return achados;
    }

    // Monta um achado vermelho com confianca maxima, regra certa nao chuta.
    private static Achado Novo(string repositorio, string arquivo, int linha,
        string regra, string descricao, int gravidade) =>
        new(repositorio, arquivo, linha, regra, descricao, gravidade, confianca: 5);

    // Linha do no na arvore, comecando em 1.
    private static int LinhaDe(SyntaxNode no) =>
        no.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
}