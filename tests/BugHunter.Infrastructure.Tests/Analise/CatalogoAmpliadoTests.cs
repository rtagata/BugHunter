// Fase 3 - Passo 10.5
using BugHunter.Infrastructure;
using Xunit.Abstractions;

namespace BugHunter.Infrastructure.Tests;

// Teste do catalogo ampliado com evidencia rotulada: arquivo com os
// defeitos das familias novas e arquivo limpo sem nenhum achado.
public sealed class CatalogoAmpliadoTests(ITestOutputHelper saida)
{
    // Confere as regras novas e o codigo limpo.
    [Fact]
    public void CatalogoAmpliadoAchaFamiliasNovas()
    {
        var analisador = new AnalisadorDeterministico();

        var comDefeito = """
            public class Api
            {
                [HttpGet]
                public string Admin() { return "ok"; }

                public async void Processar() { }

                public string Buscar(string nome)
                {
                    var sql = "SELECT * FROM clientes WHERE nome = " + nome;
                    return sql;
                }

                public bool Entrar(string senhaDigitada, string senhaSalva)
                {
                    return senhaDigitada == senhaSalva;
                }

                public void Configurar(object politica)
                {
                    politica.ToString();
                    var cors = "AllowAnyOrigin";
                    Console.WriteLine(cors);
                }

                public DateTime Agora() { return DateTime.Now; }
            }
            """;

        var achados = analisador.Analisar("alvo", "src/Api.cs", comDefeito);
        foreach (var a in achados)
            saida.WriteLine($"Achado: {a.Regra} linha={a.Linha} {a.Descricao}");

        Assert.Contains(achados, a => a.Regra == "endpoint-sem-autorizacao");
        Assert.Contains(achados, a => a.Regra == "async-void");
        Assert.Contains(achados, a => a.Regra == "sql-concatenado");
        Assert.Contains(achados, a => a.Regra == "senha-texto-puro");
        Assert.Contains(achados, a => a.Regra == "datetime-local");

        var limpo = """
            public class Api
            {
                [HttpGet]
                [Authorize]
                public string Perfil() { return "ok"; }
                public DateTime Agora() { return DateTime.UtcNow; }
            }
            """;

        var nenhum = analisador.Analisar("alvo", "src/Api.cs", limpo);
        saida.WriteLine($"Caso codigo limpo: achados={nenhum.Count} esperado=0");
        Assert.Empty(nenhum);
    }
}