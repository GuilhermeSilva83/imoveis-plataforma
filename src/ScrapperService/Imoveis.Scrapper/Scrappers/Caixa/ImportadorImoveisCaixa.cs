namespace ImoveisCrawler.Scrappers.Caixa;

/// <summary>
/// Contrato de persistência. Implemente com o seu banco (EF Core, Dapper, ADO.NET...).
/// A chave natural do imóvel é <see cref="ImovelCaixa.NumeroImovel"/>: faça "upsert" por ela.
/// </summary>
public interface IImovelCaixaRepository
{
    Task SalvarAsync(IReadOnlyCollection<ImovelCaixa> imoveis, CancellationToken ct = default);
}

/// <summary>Baixa as listas (em memória) e grava no banco via repositório.</summary>
public class ImportadorImoveisCaixa
{
    private readonly BaixadorImoveisCaixa _baixador;
    private readonly IImovelCaixaRepository _repositorio;

    public ImportadorImoveisCaixa(BaixadorImoveisCaixa baixador, IImovelCaixaRepository repositorio)
    {
        _baixador = baixador;
        _repositorio = repositorio;
    }

    /// <summary>Importa uma UF por vez; cada UF é gravada separadamente.</summary>
    public async Task<ResumoImportacao> ImportarAsync(IEnumerable<string> ufs, CancellationToken ct = default)
    {
        var resumo = new ResumoImportacao();

        foreach (var uf in ufs)
        {
            try
            {
                var lista = await _baixador.BaixarUfAsync(uf, ct);
                await _repositorio.SalvarAsync(lista.Imoveis, ct);

                resumo.ImoveisGravadosPorUf[uf] = lista.Imoveis.Count;
                foreach (var e in lista.Erros) resumo.LinhasComErro.Add($"{uf} - {e}");
            }
            catch (Exception ex) when (ex is HttpRequestException or InvalidDataException or ArgumentException)
            {
                resumo.FalhasPorUf[uf] = ex.Message;
            }
        }

        return resumo;
    }
}

public class ResumoImportacao
{
    public Dictionary<string, int> ImoveisGravadosPorUf { get; } = new();
    public Dictionary<string, string> FalhasPorUf { get; } = new();
    public List<string> LinhasComErro { get; } = new();
}
