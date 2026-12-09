using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace ImoveisCrawler.Scrappers.Caixa;

/// <summary>
/// Lê os arquivos "Lista_imoveis_XX.csv" da Caixa (qualquer UF).
///
/// Formato esperado:
///   - Encoding ISO-8859-1 (Latin1), separador ';', sem aspas;
///   - Linhas iniciais: em branco, título + "Data de geração", cabeçalho das colunas
///     e outra linha em branco; os dados começam logo depois do cabeçalho;
///   - Valores monetários em pt-BR (136.584,86); desconto e áreas com ponto decimal (37.06);
///   - Campos com espaços sobrando no início/fim.
/// </summary>
public static class LeitorImoveisCaixa
{
    private const char Separador = ';';
    private const int TotalColunas = 12;

    private static readonly CultureInfo PtBr = new("pt-BR");
    private static readonly CultureInfo Invariante = CultureInfo.InvariantCulture;

    private static readonly Regex RxAreaTotal = new(@"([\d.]+)\s+de\s+área\s+total", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex RxAreaPrivativa = new(@"([\d.]+)\s+de\s+área\s+privativa", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex RxAreaTerreno = new(@"([\d.]+)\s+de\s+área\s+do\s+terreno", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex RxQuartos = new(@"(\d+)\s+qto\(s\)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex RxSalas = new(@"(\d+)\s+sala\(s\)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex RxLavabos = new(@"(\d+)\s+lavabo\(s\)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex RxVagas = new(@"(\d+)\s+vaga\(s\)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    /// <summary>Lê um arquivo de imóveis (um estado) do disco.</summary>
    public static ListaImoveisCaixa Ler(string caminho)
    {
        using var stream = File.OpenRead(caminho);
        return Ler(stream, caminho);
    }

    /// <summary>
    /// Lê o conteúdo do CSV a partir de um Stream (ex.: MemoryStream com o arquivo baixado).
    /// O conteúdo deve estar em ISO-8859-1, como a Caixa publica.
    /// </summary>
    /// <param name="origem">Nome/URL usado apenas para identificar a origem em mensagens e no resultado.</param>
    public static ListaImoveisCaixa Ler(Stream stream, string origem)
    {
        // Encoding.Latin1 = ISO-8859-1 (disponível no .NET 5+)
        using var reader = new StreamReader(stream, Encoding.Latin1, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
        return Ler(reader, origem);
    }

    /// <summary>Lê a partir de um TextReader já aberto com o encoding correto.</summary>
    public static ListaImoveisCaixa Ler(TextReader reader, string origem)
    {
        var resultado = new ListaImoveisCaixa { Origem = origem };

        bool cabecalhoEncontrado = false;
        int numeroLinha = 0;
        string? linha;

        while ((linha = reader.ReadLine()) != null)
        {
            numeroLinha++;

            if (string.IsNullOrWhiteSpace(linha))
                continue;

            var campos = linha.Split(Separador);

            if (!cabecalhoEncontrado)
            {
                // Antes do cabeçalho: procura a data de geração e o cabeçalho das colunas.
                LerDataGeracao(campos, resultado);

                if (EhCabecalho(campos))
                    cabecalhoEncontrado = true;

                continue;
            }

            try
            {
                resultado.Imoveis.Add(CriarImovel(campos));
            }
            catch (Exception ex)
            {
                resultado.Erros.Add($"Linha {numeroLinha}: {ex.Message}");
            }
        }

        if (!cabecalhoEncontrado)
            throw new InvalidDataException(
                $"Cabeçalho (\"N° do imóvel;UF;Cidade;...\") não encontrado em '{origem}'. O conteúdo não parece ser a lista de imóveis da Caixa.");

        return resultado;
    }

    /// <summary>Lê vários arquivos (ex.: todos os estados) e devolve todos os imóveis juntos.</summary>
    public static List<ImovelCaixa> LerVarios(IEnumerable<string> caminhos)
    {
        var todos = new List<ImovelCaixa>();
        foreach (var caminho in caminhos)
            todos.AddRange(Ler(caminho).Imoveis);
        return todos;
    }

    /// <summary>Lê todos os arquivos que combinam com o padrão (padrão: Lista_imoveis_*.csv) de uma pasta.</summary>
    public static List<ImovelCaixa> LerPasta(string pasta, string padrao = "Lista_imoveis_*.csv") =>
        LerVarios(Directory.EnumerateFiles(pasta, padrao).OrderBy(f => f, StringComparer.OrdinalIgnoreCase));

    // ---------------------------------------------------------------------

    private static bool EhCabecalho(string[] campos) =>
        campos.Length >= TotalColunas
        && campos[1].Trim().Equals("UF", StringComparison.OrdinalIgnoreCase)
        && campos[2].Trim().Equals("Cidade", StringComparison.OrdinalIgnoreCase);

    private static void LerDataGeracao(string[] campos, ListaImoveisCaixa resultado)
    {
        for (int i = 0; i < campos.Length - 1; i++)
        {
            if (campos[i].Trim().StartsWith("Data de gera", StringComparison.OrdinalIgnoreCase)
                && DateTime.TryParseExact(campos[i + 1].Trim(), "dd/MM/yyyy", PtBr, DateTimeStyles.None, out var data))
            {
                resultado.DataGeracao = data;
                return;
            }
        }
    }

    private static ImovelCaixa CriarImovel(string[] c)
    {
        if (c.Length < TotalColunas)
            throw new FormatException($"esperadas {TotalColunas} colunas, encontradas {c.Length}.");

        var imovel = new ImovelCaixa
        {
            NumeroImovel = long.Parse(c[0].Trim(), Invariante),
            Uf = c[1].Trim(),
            Cidade = c[2].Trim(),
            Bairro = c[3].Trim(),
            Endereco = c[4].Trim(),
            Preco = decimal.Parse(c[5].Trim(), NumberStyles.Number, PtBr),
            ValorAvaliacao = decimal.Parse(c[6].Trim(), NumberStyles.Number, PtBr),
            DescontoPercentual = decimal.Parse(c[7].Trim(), NumberStyles.Number, Invariante),
            AceitaFinanciamento = c[8].Trim().Equals("Sim", StringComparison.OrdinalIgnoreCase),
            Descricao = c[9].Trim(),
            ModalidadeVenda = c[10].Trim(),
            LinkAcesso = c[11].Trim()
        };

        PreencherDadosDaDescricao(imovel);
        return imovel;
    }

    /// <summary>
    /// Descrição típica:
    /// "Casa, 116.12 de área total, 116.12 de área privativa, 224.29 de área do terreno, 2 qto(s), a.serv, WC, 1 sala(s), cozinha."
    /// </summary>
    private static void PreencherDadosDaDescricao(ImovelCaixa imovel)
    {
        var desc = imovel.Descricao;
        if (string.IsNullOrEmpty(desc))
            return;

        int virgula = desc.IndexOf(',');
        var tipo = (virgula >= 0 ? desc[..virgula] : desc).Trim().TrimEnd('.');
        imovel.Tipo = tipo.Length > 0 ? tipo : null;

        imovel.AreaTotal = ExtrairDecimal(RxAreaTotal, desc);
        imovel.AreaPrivativa = ExtrairDecimal(RxAreaPrivativa, desc);
        imovel.AreaTerreno = ExtrairDecimal(RxAreaTerreno, desc);
        imovel.Quartos = ExtrairInt(RxQuartos, desc);
        imovel.Salas = ExtrairInt(RxSalas, desc);
        imovel.Lavabos = ExtrairInt(RxLavabos, desc);
        imovel.VagasGaragem = ExtrairInt(RxVagas, desc);
    }

    private static decimal? ExtrairDecimal(Regex rx, string texto)
    {
        var m = rx.Match(texto);
        return m.Success && decimal.TryParse(m.Groups[1].Value, NumberStyles.Number, Invariante, out var v) ? v : null;
    }

    private static int? ExtrairInt(Regex rx, string texto)
    {
        var m = rx.Match(texto);
        return m.Success && int.TryParse(m.Groups[1].Value, NumberStyles.None, Invariante, out var v) ? v : null;
    }
}
