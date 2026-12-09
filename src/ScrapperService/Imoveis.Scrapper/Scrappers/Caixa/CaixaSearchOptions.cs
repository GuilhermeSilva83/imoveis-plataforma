#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

using AngleSharp.Dom;

namespace ImoveisCrawler.Scrappers.Caixa;

// =====================================================================
// Caixa  (two chained POSTs, then parse the returned list)
// =====================================================================

/// <summary>Values that were hardcoded in the TS version. Bind from appsettings "Caixa".</summary>
public sealed class CaixaSearchOptions
{
    public string State { get; set; } = "SP";
    public int CityCode { get; set; } = 9851;
    public int Bedrooms { get; set; } = 2;
}
