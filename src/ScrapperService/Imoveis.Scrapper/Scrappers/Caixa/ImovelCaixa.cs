using System.Globalization;

namespace ImoveisCrawler.Scrappers.Caixa;

/// <summary>
/// Representa uma linha (um imóvel) das listas de imóveis da Caixa.
/// Os campos de "Descrição" são extraídos automaticamente pelo leitor.
/// </summary>
public class ImovelCaixa
{
    // ----- Colunas do CSV -----

    /// <summary>Coluna "N° do imóvel".</summary>
    public long NumeroImovel { get; set; }

    /// <summary>Coluna "UF" (ex.: "SP", "MT").</summary>
    public string Uf { get; set; } = string.Empty;

    public string Cidade { get; set; } = string.Empty;
    public string Bairro { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;

    /// <summary>Coluna "Preço" (valor de venda).</summary>
    public decimal Preco { get; set; }

    /// <summary>Coluna "Valor de avaliação".</summary>
    public decimal ValorAvaliacao { get; set; }

    /// <summary>Coluna "Desconto", em percentual (ex.: 37.06 = 37,06%).</summary>
    public decimal DescontoPercentual { get; set; }

    /// <summary>Coluna "Financiamento" ("Sim" / "Não").</summary>
    public bool AceitaFinanciamento { get; set; }

    /// <summary>Coluna "Descrição" exatamente como veio no arquivo.</summary>
    public string Descricao { get; set; } = string.Empty;

    /// <summary>Coluna "Modalidade de venda" (ex.: "Leilão SFI - Edital Único").</summary>
    public string ModalidadeVenda { get; set; } = string.Empty;

    /// <summary>Coluna "Link de acesso".</summary>
    public string LinkAcesso { get; set; } = string.Empty;

    // ----- Dados extraídos da Descrição (null = não informado) -----

    /// <summary>Primeiro item da descrição: Casa, Apartamento, Terreno, Prédio...</summary>
    public string? Tipo { get; set; }

    /// <summary>Em m².</summary>
    public decimal? AreaTotal { get; set; }

    /// <summary>Em m².</summary>
    public decimal? AreaPrivativa { get; set; }

    /// <summary>Em m².</summary>
    public decimal? AreaTerreno { get; set; }

    public int? Quartos { get; set; }
    public int? Salas { get; set; }
    public int? Lavabos { get; set; }
    public int? VagasGaragem { get; set; }

    public override string ToString() =>
        $"{NumeroImovel} | {Tipo} | {Cidade}/{Uf} | {Bairro} | {Preco.ToString("C", new CultureInfo("pt-BR"))}";
}
