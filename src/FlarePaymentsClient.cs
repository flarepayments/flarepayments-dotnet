using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace FlarePayments;

/// <summary>Ajustes do cliente.</summary>
public sealed record FlarePaymentsOptions
{
    /// <summary>So https, ou localhost em teste.</summary>
    public string BaseUrl { get; init; } = "https://api.flarepayments.com/v1";
    /// <summary>Tempo maximo por tentativa.</summary>
    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(60);
    /// <summary>Repeticoes automaticas. Cobranca sem ReferenceId nunca e repetida.</summary>
    public int MaxRetries { get; init; } = 2;
}

/// <summary>Filtros das listagens.</summary>
public sealed record ListFilters
{
    /// <summary>De 1 a 100.</summary>
    public int? Limit { get; init; }
    /// <summary>Id do ultimo item da pagina anterior.</summary>
    public string? StartingAfter { get; init; }
    /// <summary>ISO 8601.</summary>
    public string? CreatedGte { get; init; }
    /// <summary>ISO 8601.</summary>
    public string? CreatedLte { get; init; }
    public string? PaymentMethod { get; init; }
    public string? Status { get; init; }
    /// <summary>So para transacoes: charge ou withdrawal.</summary>
    public string? Type { get; init; }

    internal Dictionary<string, string> Valores()
    {
        var r = new Dictionary<string, string>();
        foreach (var (nome, v) in new[] { ("limit", Limit?.ToString(CultureInfo.InvariantCulture)), ("starting_after", StartingAfter), ("created[gte]", CreatedGte),
                     ("created[lte]", CreatedLte), ("payment_method", PaymentMethod), ("status", Status), ("type", Type) })
            if (v != null) r[nome] = v;
        return r;
    }
}

/// <summary>Cliente da API Flare Payments. Toda chamada e real: cobranca cria Pix ou boleto e saque movimenta saldo.</summary>
public sealed class FlarePaymentsClient
{
    public FlarePaymentsClient(string apiKey, FlarePaymentsOptions? options = null)
    {
        var http = new Http(apiKey, options ?? new());
        (Charges, Withdrawals, Balance, Transactions) = (new(http), new(http), new(http), new(http));
    }

    public Charges Charges { get; }
    public Withdrawals Withdrawals { get; }
    public BalanceResource Balance { get; }
    public Transactions Transactions { get; }
}

internal static partial class Entrada
{
    [GeneratedRegex(@"\A[0-9a-fA-F]{8}(-[0-9a-fA-F]{4}){3}-[0-9a-fA-F]{12}\z")]
    private static partial Regex Uuid();

    [GeneratedRegex(@"\A[A-Za-z0-9_-]+\z")]
    private static partial Regex Identificador();

    public static string Referencia(string? v) => v != null && Uuid().IsMatch(v) ? v : throw new InvalidArgumentException("ReferenceId precisa ser um UUID");

    public static string Id(string? v) => v != null && Identificador().IsMatch(v) ? v : throw new InvalidArgumentException("Identificador vazio ou invalido");

    public static async IAsyncEnumerable<T> Todas<T>(ListFilters f, Func<ListFilters, Task<(IReadOnlyList<T>, bool)>> buscar, Func<T, string> id,
        [EnumeratorCancellation] CancellationToken cancelar = default)
    {
        var vistos = new HashSet<string> { "", f.StartingAfter ?? "" };
        while (true)
        {
            cancelar.ThrowIfCancellationRequested();
            var (itens, temMais) = await buscar(f).ConfigureAwait(false);
            // Confere a pagina inteira antes de entregar: um item repetido poderia ser somado duas vezes.
            foreach (var item in itens)
                if (!vistos.Add(id(item))) throw new InvalidResponseException("A paginacao repetiu um item");
            if (temMais && itens.Count == 0) throw new InvalidResponseException("A paginacao nao avancou");
            foreach (var item in itens) yield return item;
            if (!temMais) yield break;
            f = f with { StartingAfter = id(itens[^1]) };
        }
    }
}

/// <summary>Cobrancas.</summary>
public sealed class Charges
{
    private readonly Http _http;
    internal Charges(Http http) => _http = http;

    /// <summary>
    /// Cria uma cobranca Pix ou boleto. Valores em centavos.
    /// Grave o ReferenceId antes de chamar: com ele, repetir nao cobra duas vezes.
    /// </summary>
    public async Task<CreatedCharge> CreateAsync(ChargeRequest dados, CancellationToken cancelar = default)
    {
        if (dados.ReferenceId != null) Entrada.Referencia(dados.ReferenceId);
        if (dados.PaymentMethod is not ("pix" or "boleto")) throw new InvalidArgumentException("PaymentMethod precisa ser pix ou boleto");
        return await _http.Criar("/charges", dados, dados.ReferenceId, l =>
        {
            var c = CreatedCharge.Ler(l);
            if (!c.Success) throw new RespostaInvalida("a API nao confirmou a criacao");
            var falta = dados.PaymentMethod == "pix" ? c.FeeCents == null || c.NetCents == null || c.PixCopyPaste == null : c.BoletoUrl == null || c.Barcode == null;
            return falta ? throw new RespostaInvalida("campo do metodo de pagamento ausente") : c;
        }, cancelar).ConfigureAwait(false);
    }

    public async Task<ChargeDetail> GetAsync(string id, CancellationToken cancelar = default)
        => await _http.Consultar("/charges/" + Entrada.Id(id), ChargeDetail.Ler, cancelar).ConfigureAwait(false);

    /// <summary>Use Paid para liberar o produto ou servico.</summary>
    public async Task<ChargeStatus> StatusAsync(string id, CancellationToken cancelar = default)
        => await _http.Consultar($"/charges/{Entrada.Id(id)}/status", ChargeStatus.Ler, cancelar).ConfigureAwait(false);

    /// <summary>Uma pagina.</summary>
    public async Task<ChargePage> ListAsync(ListFilters? f = null, CancellationToken cancelar = default)
    {
        if (f?.Type != null) throw new InvalidArgumentException("Type vale so para transacoes");
        return await _http.Consultar("/charges", ChargePage.Ler, cancelar, f?.Valores()).ConfigureAwait(false);
    }

    /// <summary>Todas as paginas, buscadas conforme o uso.</summary>
    public IAsyncEnumerable<Charge> ListAllAsync(ListFilters? f = null, CancellationToken cancelar = default)
        => Entrada.Todas(f ?? new(), async x => { var p = await ListAsync(x, cancelar).ConfigureAwait(false); return (p.Data, p.HasMore); }, c => c.Id, cancelar);
}

/// <summary>Saques.</summary>
public sealed class Withdrawals
{
    private readonly Http _http;
    internal Withdrawals(Http http) => _http = http;

    /// <summary>Solicita um saque via Pix. Valores em centavos.</summary>
    public async Task<Payout> CreateAsync(PayoutRequest dados, CancellationToken cancelar = default)
        => await _http.Criar("/withdrawals", dados, Entrada.Referencia(dados.ReferenceId), Payout.Ler, cancelar).ConfigureAwait(false);

    public async Task<Payout> GetAsync(string payoutId, CancellationToken cancelar = default)
        => await _http.Consultar("/withdrawals/" + Entrada.Id(payoutId), Payout.Ler, cancelar).ConfigureAwait(false);
}

/// <summary>Saldo.</summary>
public sealed class BalanceResource
{
    private readonly Http _http;
    internal BalanceResource(Http http) => _http = http;

    /// <summary>Available e Pending em centavos. Summary e so para exibicao.</summary>
    public Task<Balance> GetAsync(CancellationToken cancelar = default) => _http.Consultar("/balance", Balance.Ler, cancelar);
}

/// <summary>Cobrancas e saques em uma lista so.</summary>
public sealed class Transactions
{
    private readonly Http _http;
    internal Transactions(Http http) => _http = http;

    /// <summary>Uma pagina.</summary>
    public Task<TransactionPage> ListAsync(ListFilters? f = null, CancellationToken cancelar = default)
        => _http.Consultar("/transactions", TransactionPage.Ler, cancelar, f?.Valores());

    /// <summary>Todas as paginas, buscadas conforme o uso.</summary>
    public IAsyncEnumerable<Transaction> ListAllAsync(ListFilters? f = null, CancellationToken cancelar = default)
        => Entrada.Todas(f ?? new(), async x => { var p = await ListAsync(x, cancelar).ConfigureAwait(false); return (p.Data, p.HasMore); }, t => t.Id, cancelar);
}
