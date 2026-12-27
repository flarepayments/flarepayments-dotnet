using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace FlarePayments;

internal sealed class RespostaInvalida(string mensagem) : Exception(mensagem);

/// <summary>Confere os campos da resposta. Campo obrigatorio ausente e erro, nunca vazio.</summary>
internal readonly struct Leitor
{
    private readonly JsonElement _dados;

    public Leitor(JsonElement e)
    {
        if (e.ValueKind != JsonValueKind.Object) throw new RespostaInvalida("a resposta nao e um objeto");
        _dados = e;
    }

    private JsonElement? Campo(string nome, bool obrigatorio, bool nulo, params JsonValueKind[] tipos)
    {
        var existe = _dados.TryGetProperty(nome, out var e);
        if (!existe || e.ValueKind == JsonValueKind.Null)
        {
            if ((obrigatorio && !existe) || !nulo) throw new RespostaInvalida($"campo {nome} ausente");
            return null;
        }
        if (!tipos.Contains(e.ValueKind)) throw new RespostaInvalida($"campo {nome} com tipo inesperado");
        return e;
    }

    private static long? Inteiro(string nome, JsonElement? e)
        => e is not { } v ? null : v.TryGetInt64(out var n) ? n : throw new RespostaInvalida($"campo {nome} nao e inteiro");

    public string Texto(string n) => Campo(n, true, false, JsonValueKind.String)!.Value.GetString()!;
    public string? TextoOpcional(string n, bool obrigatorio) => Campo(n, obrigatorio, true, JsonValueKind.String)?.GetString();
    public long Inteiro(string n) => Inteiro(n, Campo(n, true, false, JsonValueKind.Number))!.Value;
    public long? InteiroOpcional(string n, bool obrigatorio) => Inteiro(n, Campo(n, obrigatorio, true, JsonValueKind.Number));
    public bool Logico(string n) => Campo(n, true, false, JsonValueKind.True, JsonValueKind.False)!.Value.GetBoolean();

    public decimal Reais(string n)
        => Campo(n, true, false, JsonValueKind.Number)!.Value.TryGetDecimal(out var v) ? v : throw new RespostaInvalida($"campo {n} com tipo inesperado");

    public Leitor Objeto(string n) => new(Campo(n, true, false, JsonValueKind.Object)!.Value);

    public IReadOnlyList<T> Lista<T>(string n, Func<Leitor, T> ler)
        => Campo(n, true, false, JsonValueKind.Array)!.Value.EnumerateArray().Select(e => ler(new Leitor(e))).ToArray();
}
