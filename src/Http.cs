using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace FlarePayments;

internal sealed class Http
{
    public const string Versao = "0.1.0";
    private const string Incerto = "Resultado incerto: a operacao pode ter sido concluida. Nao crie outra. Repita com o mesmo ReferenceId ou consulte antes.";
    private static readonly int[] Repetiveis = [429, 500, 502, 503, 504];
    private static readonly JsonSerializerOptions Json = new() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };

    // Funcao, para a chave nao aparecer em impressao nem em serializacao.
    private readonly Func<string> _chave;
    private readonly string _base;
    private readonly TimeSpan _timeout;
    private readonly int _repeticoes;

    // Sem conexao reaproveitada, para nada ser reenviado por baixo.
    private static readonly HttpClient Cliente = new(new SocketsHttpHandler
    {
        AllowAutoRedirect = false, UseCookies = false, PooledConnectionLifetime = TimeSpan.Zero,
    }) { Timeout = System.Threading.Timeout.InfiniteTimeSpan };

    private readonly record struct Resposta(int? Status, byte[] Dados, int? Espera);

    public Http(string chave, FlarePaymentsOptions o)
    {
        if (string.IsNullOrEmpty(chave) || chave.Any(c => c < 0x21 || c > 0x7e)) throw new InvalidArgumentException("Chave de API vazia ou invalida");
        if (!Uri.TryCreate(o.BaseUrl, UriKind.Absolute, out var u) || u.UserInfo != "" || o.BaseUrl.AsSpan().ContainsAny('?', '#')
            || !(u.Scheme == "https" || (u.Scheme == "http" && u.Host is "localhost" or "127.0.0.1")))
            throw new InvalidArgumentException("O endereco da API precisa usar https, sem consulta (?) nem fragmento (#)");
        _chave = () => chave;
        _base = o.BaseUrl.TrimEnd('/');
        _timeout = o.Timeout;
        _repeticoes = Math.Max(0, o.MaxRetries);
    }

    private async Task<Resposta> Enviar(HttpMethod metodo, string url, byte[]? corpo, CancellationToken cancelar)
    {
        using var p = new HttpRequestMessage(metodo, url);
        p.Headers.TryAddWithoutValidation("Authorization", "Bearer " + _chave());
        p.Headers.TryAddWithoutValidation("Accept", "application/json");
        p.Headers.TryAddWithoutValidation("User-Agent", "flarepayments-sdk-dotnet/" + Versao);
        p.Headers.ConnectionClose = true;
        if (corpo != null) p.Content = new ByteArrayContent(corpo) { Headers = { ContentType = new MediaTypeHeaderValue("application/json") } };
        using var limite = CancellationTokenSource.CreateLinkedTokenSource(cancelar);
        limite.CancelAfter(_timeout);
        try
        {
            using var r = await Cliente.SendAsync(p, limite.Token).ConfigureAwait(false);
            var dados = await r.Content.ReadAsByteArrayAsync(limite.Token).ConfigureAwait(false);
            var espera = r.Headers.TryGetValues("Retry-After", out var v) && uint.TryParse(v.First(), out var s) && s < 1_000_000_000 ? (int?)s : null;
            return new((int)r.StatusCode, dados, espera);
        }
        catch (Exception e) when (e is HttpRequestException or OperationCanceledException or IOException)
        {
            return new(null, [], null);
        }
    }

    public Task<T> Consultar<T>(string caminho, Func<Leitor, T> ler, CancellationToken cancelar, IReadOnlyDictionary<string, string>? filtros = null)
        => Pedir(HttpMethod.Get, caminho + (filtros is { Count: > 0 }
            ? "?" + string.Join("&", filtros.Select(f => Uri.EscapeDataString(f.Key) + "=" + Uri.EscapeDataString(f.Value))) : ""), null, null, ler, cancelar);

    public Task<T> Criar<T>(string caminho, object corpo, string? referencia, Func<Leitor, T> ler, CancellationToken cancelar)
    {
        byte[] bruto;
        try
        {
            bruto = JsonSerializer.SerializeToUtf8Bytes(corpo, corpo.GetType(), Json);
        }
        catch (Exception e) when (e is NotSupportedException or JsonException or ArgumentException or InvalidOperationException)
        {
            throw new InvalidArgumentException("O pedido tem um valor que nao pode virar JSON");
        }
        return Pedir(HttpMethod.Post, caminho, bruto, referencia, ler, cancelar);
    }

    private async Task<T> Pedir<T>(HttpMethod metodo, string caminho, byte[]? corpo, string? referencia, Func<Leitor, T> ler, CancellationToken cancelar)
    {
        cancelar.ThrowIfCancellationRequested();
        var criacao = corpo != null;
        var incerto = false;
        for (var tentativa = 1; ; tentativa++)
        {
            var r = await Enviar(metodo, _base + caminho, corpo, cancelar).ConfigureAwait(false);
            if (r.Status is >= 200 and < 300)
            {
                try
                {
                    using var j = JsonDocument.Parse(r.Dados);
                    return ler(new Leitor(j.RootElement));
                }
                catch (Exception e) when (e is JsonException or RespostaInvalida or InvalidOperationException)
                {
                    if (criacao) throw new UncertainResultException(Incerto, r.Status, null, referencia);
                    throw new InvalidResponseException("Resposta invalida: " + (e is RespostaInvalida ? e.Message : "o conteudo nao e JSON"), r.Status);
                }
            }
            var (codigo, mensagem) = LerErro(r.Dados);
            var cobranca = criacao && caminho == "/charges";
            var recusado = criacao && !cobranca && r.Status == 502 && codigo == "provider_rejected";
            var semCodigo = cobranca && r.Status == 409 && !(codigo?.Length > 0 && codigo.All(l => char.IsAsciiLetterOrDigit(l) || l is '_' or '.' or '-'));
            if (criacao && !recusado && (r.Status is null or < 400 or >= 500 || semCodigo)) incerto = true;
            var repete = !recusado && (r.Status is null || Repetiveis.Contains(r.Status.Value));
            if (repete && !cancelar.IsCancellationRequested && tentativa <= _repeticoes && (!criacao || referencia != null) && (r.Espera ?? 0) <= 60)
            {
                var pausa = r.Espera is { } s ? TimeSpan.FromSeconds(s)
                    : TimeSpan.FromSeconds(Math.Min(8, 0.25 * Math.Pow(2, tentativa)) * (0.5 + Random.Shared.NextDouble() / 2));
                try
                {
                    await Task.Delay(pausa, cancelar).ConfigureAwait(false);
                    continue;
                }
                catch (OperationCanceledException)
                {
                    // Segue para o erro, que diz se o resultado e incerto.
                }
            }
            throw Erro(r, codigo, mensagem, incerto, recusado, referencia);
        }
    }

    private static string? Texto(JsonElement e, string nome)
        => e.TryGetProperty(nome, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    /// <summary>Codigo e mensagem de um erro, como vieram.</summary>
    private static (string? Codigo, string? Mensagem) LerErro(byte[] dados)
    {
        try
        {
            using var j = JsonDocument.Parse(dados);
            if (j.RootElement.ValueKind == JsonValueKind.Object)
            {
                // O formato antigo traz o codigo em texto e a mensagem na raiz.
                var novo = j.RootElement.TryGetProperty("error", out var e) && e.ValueKind == JsonValueKind.Object;
                return novo ? (Texto(e, "code"), Texto(e, "message")) : (Texto(j.RootElement, "error"), Texto(j.RootElement, "message"));
            }
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException) // texto invalido dentro do JSON
        {
            // Um bloqueio antes da API responde sem JSON.
        }
        return (null, null);
    }

    private FlarePaymentsException Erro(Resposta r, string? lido, string? mensagem, bool incerto, bool recusado, string? refe)
    {
        var (s, t) = (r.Status, r.Espera);
        var codigo = lido?.Replace(_chave(), "[chave]");
        var m = mensagem?.Replace(_chave(), "[chave]") ?? $"A API respondeu {s}";
        return (lido, s) switch
        {
            ("boleto_processing", _) => new ProcessingException(m, s, codigo, refe, t),
            ("charge_processing", _) => new UncertainResultException(Incerto, s, codigo, refe, t),
            _ when incerto => new UncertainResultException(Incerto, s, codigo, refe, t),
            _ when recusado => new RejectedException(m, s, codigo, refe, t),
            ("insufficient_balance", _) => new InsufficientBalanceException(m, s, codigo, refe, t),
            (_, null) => new ApiConnectionException("Falha de conexao com a API", referenceId: refe),
            (_, < 400) => new InvalidResponseException(m, s, codigo, refe, t),
            (_, >= 500) => new ServerException(m, s, codigo, refe, t),
            (_, 401) => new AuthenticationException(m, s, codigo, refe, t),
            (_, 403) => new PermissionDeniedException(m, s, codigo, refe, t),
            (_, 404) => new NotFoundException(m, s, codigo, refe, t),
            (_, 409) => new ConflictException(m, s, codigo, refe, t),
            (_, 429) => new RateLimitException(m, s, codigo, refe, t),
            _ => new ValidationException(m, s, codigo, refe, t),
        };
    }
}
