// Fase 1 - Passo 3
using BugHunter.Domain;
using BugHunter.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit.Abstractions;

namespace BugHunter.Infrastructure.Tests;

// Teste de persistencia com evidencia rotulada: salva achado e ficha,
// reabre o banco e confere que nada se perdeu e nada duplicou.
public sealed class PersistenciaTests(ITestOutputHelper saida)
{
    // Confere salvar, reler e recusar duplicado pela impressao digital.
    [Fact]
    public async Task AchadoEFichaSobrevivemERepetidoNaoDuplica()
    {
        using var conexao = new SqliteConnection("Data Source=:memory:");
        conexao.Open();
        var opcoes = new DbContextOptionsBuilder<BugHunterDbContext>()
            .UseSqlite(conexao).Options;

        await using (var banco = new BugHunterDbContext(opcoes))
        {
            await banco.Database.EnsureCreatedAsync();
            var repo = new RepositorioVigiado(
                "https://github.com/rtagata/BugHunter-Alvo-DotNet-Pagamentos");
            banco.Repositorios.Add(repo);

            var achados = new RepositorioDeAchados(banco);
            var achado = new Achado(repo.Nome, "src/ServicoTransferencia.cs", 42,
                "saldo-negativo", "Transferencia permite saldo ficar negativo", 5, 4);
            achado.MarcarAmarelo("Risco aceito ate a proxima entrega",
                DateTimeOffset.UtcNow.AddDays(30));

            var guardou = await achados.GuardarSeNovoAsync(achado);
            saida.WriteLine($"Caso 1 guardou achado novo: {guardou} esperado=True");
            Assert.True(guardou);
            await banco.SaveChangesAsync();
        }

        await using (var banco = new BugHunterDbContext(opcoes))
        {
            var achados = new RepositorioDeAchados(banco);
            var lista = await achados.ListarAsync();
            var lido = Assert.Single(lista);
            saida.WriteLine($"Caso 2 releu do banco: regra={lido.Regra} bandeira={lido.Bandeira} motivo={lido.MotivoAmarelo}");
            Assert.Equal(Bandeira.Amarelo, lido.Bandeira);

            var repoLido = await banco.Repositorios.SingleAsync();
            saida.WriteLine($"Caso 3 ficha releu: nome={repoLido.Nome} intervalo={repoLido.IntervaloRonda} ativo={repoLido.Ativo}");
            Assert.Equal("BugHunter-Alvo-DotNet-Pagamentos", repoLido.Nome);

            var repetido = new Achado(lido.Repositorio, lido.Arquivo, lido.Linha,
                lido.Regra, "mesmo problema de novo", 5, 4);
            var guardouDeNovo = await achados.GuardarSeNovoAsync(repetido);
            saida.WriteLine($"Caso 4 repetido nao duplica: guardou={guardouDeNovo} esperado=False total={await banco.Achados.CountAsync()}");
            Assert.False(guardouDeNovo);
        }
    }
}