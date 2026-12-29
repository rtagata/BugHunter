// Fase 1 - Passo 2
namespace BugHunter.Domain;

// Repositorio vigiado e a ficha de cada repositorio que o BugHunter monitora.
// Nasce somente com a URL: o nome e extraido do endereco e o intervalo
// padrao da ronda automatica e de 6 horas.
public sealed class RepositorioVigiado
{
    // Cria a ficha a partir da URL, com ronda padrao de 6 horas.
    public RepositorioVigiado(string endereco)
        : this(endereco, TimeSpan.FromHours(6))
    {
    }

    // Cria a ficha a partir da URL, com intervalo de ronda informado.
    public RepositorioVigiado(string endereco, TimeSpan intervaloRonda)
    {
        if (string.IsNullOrWhiteSpace(endereco) ||
            !Uri.TryCreate(endereco.Trim(), UriKind.Absolute, out var uri) ||
            uri.Scheme is not ("http" or "https"))
            throw new ArgumentException("Endereco precisa ser uma URL valida.", nameof(endereco));
        if (intervaloRonda < TimeSpan.FromHours(1))
            throw new ArgumentOutOfRangeException(nameof(intervaloRonda),
                "Intervalo de ronda minimo e 1 hora.");

        Endereco = endereco.Trim();
        Nome = ExtrairNome(Endereco);
        IntervaloRonda = intervaloRonda;
        Ativo = true;
    }

    public string Nome { get; private set; }
    public string Endereco { get; private set; }
    public TimeSpan IntervaloRonda { get; private set; }
    public bool Ativo { get; private set; }
    public DateTimeOffset? UltimaVarredura { get; private set; }

    // Pausa a vigilancia sem apagar a ficha.
    public void Pausar() => Ativo = false;

    // Reativa a vigilancia pausada.
    public void Reativar() => Ativo = true;

    // Registra que uma varredura terminou agora.
    public void RegistrarVarredura(DateTimeOffset quando) => UltimaVarredura = quando;

    // Diz se esta na hora da proxima ronda automatica.
    public bool HoraDaRonda(DateTimeOffset agora)
    {
        if (!Ativo) return false;
        if (UltimaVarredura is null) return true;
        return agora - UltimaVarredura.Value >= IntervaloRonda;
    }

    // Extrai o nome do repositorio do final da URL.
    private static string ExtrairNome(string endereco)
    {
        var limpo = endereco.TrimEnd('/');
        if (limpo.EndsWith(".git", StringComparison.OrdinalIgnoreCase))
            limpo = limpo[..^4];

        var nome = limpo[(limpo.LastIndexOf('/') + 1)..];
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nao foi possivel extrair o nome da URL.", nameof(endereco));

        return nome;
    }
}