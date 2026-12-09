namespace ImoveisCrawler.Scrappers.Caixa;

/// <summary>Resultado da leitura de um arquivo de imóveis da Caixa.</summary>
public class ListaImoveisCaixa
{
    /// <summary>Caminho do arquivo ou URL de onde a lista foi lida.</summary>
    public string Origem { get; set; } = string.Empty;

    /// <summary>Data informada no cabeçalho do arquivo ("Data de geração"), se encontrada.</summary>
    public DateTime? DataGeracao { get; set; }

    public List<ImovelCaixa> Imoveis { get; } = new();

    /// <summary>Linhas que não puderam ser lidas (número da linha no arquivo + motivo).</summary>
    public List<string> Erros { get; } = new();
}
