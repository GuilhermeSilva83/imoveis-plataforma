using System.Text.RegularExpressions;

namespace ImoveisCrawler.Scrappers.Caixa;

/// <summary>
/// Baixa os CSVs de imóveis da Caixa, mantém o conteúdo apenas em memória
/// (nenhum arquivo é gravado em disco) e devolve já interpretado.
/// </summary>
public class BaixadorImoveisCaixa
{
    public const string UrlModelo = "https://venda-imoveis.caixa.gov.br/listaweb/Lista_imoveis_{0}.csv";

    public static readonly string[] TodasUfs =
    {
        "AC","AL","AP","AM","BA","CE","DF","ES","GO","MA","MT","MS","MG","PA","PB",
        "PR","PE","PI","RJ","RN","RS","RO","RR","SC","SP","SE","TO"
    };

    private readonly HttpClient _http;

    /// <param name="http">
    /// Reutilize uma única instância (ou use IHttpClientFactory). Se o servidor recusar a requisição,
    /// configure um User-Agent: http.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0").
    /// </param>
    public BaixadorImoveisCaixa(HttpClient http) => _http = http;

    /// <summary>Baixa e lê a lista de uma UF (ex.: "SP").</summary>
    public Task<ListaImoveisCaixa> BaixarUfAsync(string uf, CancellationToken ct = default)
    {
        uf = (uf ?? string.Empty).Trim().ToUpperInvariant();
        if (!Regex.IsMatch(uf, "^[A-Z]{2}$"))
            throw new ArgumentException("UF inválida. Use a sigla com 2 letras, ex.: \"SP\".", nameof(uf));

        return BaixarUrlAsync(string.Format(UrlModelo, uf), ct);
    }

    /// <summary>Baixa e lê a lista a partir de uma URL qualquer.</summary>
    public async Task<ListaImoveisCaixa> BaixarUrlAsync(string url, CancellationToken ct = default)
    {
        // O arquivo inteiro fica em memória (alguns MB no máximo).
        byte[] bytes = await _http.GetByteArrayAsync(url, ct).ConfigureAwait(false);

        using var memoria = new MemoryStream(bytes, writable: false);
        return LeitorImoveisCaixa.Ler(memoria, url);
    }

    /// <summary>
    /// Baixa várias UFs, uma de cada vez (para não sobrecarregar o servidor).
    /// Falhas de uma UF não impedem as demais: ficam em <paramref name="falhas"/>.
    /// </summary>
    public async Task<(List<ListaImoveisCaixa> Listas, Dictionary<string, Exception> Falhas)>
        BaixarUfsAsync(IEnumerable<string> ufs, CancellationToken ct = default)
    {
        var listas = new List<ListaImoveisCaixa>();
        var falhas = new Dictionary<string, Exception>();

        foreach (var uf in ufs)
        {
            ct.ThrowIfCancellationRequested();
            try { listas.Add(await BaixarUfAsync(uf, ct).ConfigureAwait(false)); }
            catch (Exception ex) when (ex is HttpRequestException or InvalidDataException or ArgumentException)
            {
                falhas[uf] = ex;
            }
        }

        return (listas, falhas);
    }
}
