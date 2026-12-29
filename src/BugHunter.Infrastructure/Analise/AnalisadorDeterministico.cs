// Fase 3 - Passo 7
using BugHunter.Domain;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BugHunter.Infrastructure;

// Analisador deterministico usa o Roslyn para achar problema com resposta
// certa, sem modelo de IA. Catalogo ampliado no Passo 10.5: seguranca,
// dinheiro e calculo, erro e fluxo, dados e concorrencia.
// Cada achado nasce vermelho com arquivo e linha.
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

        void Adicionar(SyntaxNode no, string regra, string descricao, int gravidade) =>
            achados.Add(Novo(repositorio, arquivo, LinhaDe(no), regra, descricao, gravidade));

        foreach (var variavel in raiz.DescendantNodes()
                     .OfType<VariableDeclaratorSyntax>())
        {
            var nome = variavel.Identifier.Text;
            var tipo = (variavel.Parent as VariableDeclarationSyntax)?.Type.ToString();

            if ((tipo is "double" or "float") &&
                NomesDinheiro.Any(n => nome.Contains(n, StringComparison.OrdinalIgnoreCase)))
                Adicionar(variavel, "dinheiro-double",
                    $"Dinheiro em {tipo}: '{nome}' deveria ser decimal.", 4);

            if (NomesSegredo.Any(n => nome.Contains(n, StringComparison.OrdinalIgnoreCase)) &&
                variavel.Initializer?.Value is LiteralExpressionSyntax)
                Adicionar(variavel, "segredo-no-codigo",
                    $"Segredo fixo no codigo: '{nome}' deveria vir de configuracao.", 5);
        }

        foreach (var captura in raiz.DescendantNodes().OfType<CatchClauseSyntax>())
        {
            if (captura.Block.Statements.Count == 0)
                Adicionar(captura, "excecao-engolida",
                    "Catch vazio engole o erro e finge que deu tudo certo.", 4);
            else if (captura.Block.Statements.Any(s =>
                         s.ToString().Contains("return true") ||
                         s.ToString().Contains("return Ok")))
                Adicionar(captura, "catch-sucesso-falso",
                    "Catch devolve sucesso mesmo com erro.", 4);
        }

        foreach (var metodo in raiz.DescendantNodes().OfType<MethodDeclarationSyntax>())
        {
            var atributos = metodo.AttributeLists.ToString();
            var ehEndpoint = atributos.Contains("HttpGet") ||
                             atributos.Contains("HttpPost") ||
                             atributos.Contains("HttpPut") ||
                             atributos.Contains("HttpDelete");
            if (ehEndpoint && !atributos.Contains("Authorize") &&
                !atributos.Contains("AllowAnonymous"))
                Adicionar(metodo, "endpoint-sem-autorizacao",
                    $"Endpoint '{metodo.Identifier.Text}' sem autorizacao.", 5);

            if (metodo.Modifiers.Any(m => m.Text == "async") &&
                metodo.ReturnType.ToString() == "void")
                Adicionar(metodo, "async-void",
                    $"Metodo async void '{metodo.Identifier.Text}' perde excecao.", 3);
        }

        foreach (var chamada in raiz.DescendantNodes()
                     .OfType<InvocationExpressionSyntax>())
        {
            var texto = chamada.ToString();
            if (texto.Contains("AllowAnyOrigin"))
                Adicionar(chamada, "cors-aberto",
                    "CORS liberado para qualquer origem.", 4);
            if (texto.Contains("Math.Truncate"))
                Adicionar(chamada, "truncamento-dinheiro",
                    "Truncamento em calculo, confira arredondamento.", 3);
            if ((texto.Contains("Log") || texto.Contains("Console.Write")) &&
                NomesSegredo.Any(n => texto.Contains(n, StringComparison.OrdinalIgnoreCase)))
                Adicionar(chamada, "log-sensivel",
                    "Log com dado sensivel.", 4);
            if (texto.StartsWith("Path.Combine") &&
                (texto.Contains("Request") || texto.Contains("nomeArquivo") ||
                 texto.Contains("caminhoUsuario")))
                Adicionar(chamada, "path-traversal",
                    "Caminho montado com entrada do usuario sem validar.", 5);
        }

        foreach (var binario in raiz.DescendantNodes()
                     .OfType<BinaryExpressionSyntax>())
        {
            var texto = binario.ToString();
            if (binario.IsKind(SyntaxKind.AddExpression) &&
                (texto.Contains("SELECT", StringComparison.OrdinalIgnoreCase) ||
                 texto.Contains("INSERT", StringComparison.OrdinalIgnoreCase) ||
                 texto.Contains("UPDATE", StringComparison.OrdinalIgnoreCase) ||
                 texto.Contains("DELETE", StringComparison.OrdinalIgnoreCase)))
                Adicionar(binario, "sql-concatenado",
                    "SQL montado por concatenacao, risco de injecao.", 5);

            if (binario.IsKind(SyntaxKind.EqualsExpression) &&
                NomesSegredo.Any(n => texto.Contains(n, StringComparison.OrdinalIgnoreCase)))
                Adicionar(binario, "senha-texto-puro",
                    "Segredo comparado em texto puro, deveria ser hash.", 5);
        }

        foreach (var acesso in raiz.DescendantNodes()
                     .OfType<MemberAccessExpressionSyntax>())
        {
            var texto = acesso.ToString();
            if (texto.EndsWith(".Result") || texto.EndsWith(".Wait"))
                Adicionar(acesso, "bloqueio-async",
                    "Bloqueio de tarefa assincrona pode travar a thread.", 3);
            if (texto == "DateTime.Now")
                Adicionar(acesso, "datetime-local",
                    "DateTime.Now depende do fuso da maquina, prefira UTC.", 2);
        }

        foreach (var lancamento in raiz.DescendantNodes()
                     .OfType<ThrowStatementSyntax>())
        {
            if (lancamento.Expression is IdentifierNameSyntax)
                Adicionar(lancamento, "throw-perde-pilha",
                    "throw com variavel perde a pilha original, use throw;.", 2);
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