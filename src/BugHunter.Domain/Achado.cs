// Fase 1 - Passo 1
using System.Security.Cryptography;
using System.Text;

namespace BugHunter.Domain;

// Achado e cada problema encontrado pelo BugHunter em um repositorio.
// Guarda onde esta, qual regra pegou, gravidade, confianca e bandeira.
// Nasce sempre vermelho e so muda de bandeira pela decisao do desenvolvedor,
// com motivo e prazo no amarelo e prova registrada no verde.
public sealed class Achado
{
    // Cria um achado novo, sempre com bandeira vermelha.
    public Achado(string repositorio, string arquivo, int linha, string regra,
        string descricao, int gravidade, int confianca)
    {
        if (gravidade is < 1 or > 5)
            throw new ArgumentOutOfRangeException(nameof(gravidade), "Gravidade vai de 1 a 5.");
        if (confianca is < 1 or > 5)
            throw new ArgumentOutOfRangeException(nameof(confianca), "Confianca vai de 1 a 5.");

        Repositorio = repositorio;
        Arquivo = arquivo;
        Linha = linha;
        Regra = regra;
        Descricao = descricao;
        Gravidade = gravidade;
        Confianca = confianca;
        Bandeira = Bandeira.Vermelho;
        ImpressaoDigital = CalcularImpressaoDigital(repositorio, arquivo, linha, regra);
    }

    public string Repositorio { get; private set; }
    public string Arquivo { get; private set; }
    public int Linha { get; private set; }
    public string Regra { get; private set; }
    public string Descricao { get; private set; }
    public int Gravidade { get; private set; }
    public int Confianca { get; private set; }
    public Bandeira Bandeira { get; private set; }
    public string? MotivoAmarelo { get; private set; }
    public DateTimeOffset? PrazoAmarelo { get; private set; }
    public string? ProvaVerde { get; private set; }
    public string ImpressaoDigital { get; private set; }

    // Marca amarelo: nao vou atuar, exige motivo e prazo de validade.
    public void MarcarAmarelo(string motivo, DateTimeOffset prazo)
    {
        if (string.IsNullOrWhiteSpace(motivo))
            throw new ArgumentException("Amarelo exige motivo.", nameof(motivo));

        Bandeira = Bandeira.Amarelo;
        MotivoAmarelo = motivo;
        PrazoAmarelo = prazo;
    }

    // Marca verde: corrigido, exige a prova do teste que passou.
    public void MarcarVerde(string prova)
    {
        if (string.IsNullOrWhiteSpace(prova))
            throw new ArgumentException("Verde exige prova.", nameof(prova));

        Bandeira = Bandeira.Verde;
        ProvaVerde = prova;
    }

    // Diz se o amarelo venceu e o achado volta para revisao.
    public bool AmareloVenceu(DateTimeOffset agora) =>
        Bandeira == Bandeira.Amarelo && PrazoAmarelo is { } prazo && agora > prazo;

    // Calcula a impressao digital estavel do mesmo problema.
    private static string CalcularImpressaoDigital(string repositorio, string arquivo, int linha, string regra)
    {
        var texto = $"{repositorio}|{arquivo}|{linha}|{regra}";
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(texto));
        return Convert.ToHexString(hash)[..16];
    }
}