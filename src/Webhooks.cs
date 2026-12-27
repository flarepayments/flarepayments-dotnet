using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace FlarePayments;

/// <summary>Evento com a assinatura conferida.</summary>
/// <param name="Event">Tipo do evento.</param>
/// <param name="EventId">O mesmo evento pode chegar mais de uma vez: guarde este valor.</param>
/// <param name="CreatedAt">Criacao do evento.</param>
/// <param name="Data">Valores em reais. Nulo em evento que esta versao nao conhece: use RawBody.</param>
/// <param name="RawBody">Corpo recebido.</param>
public sealed record WebhookEvent(string Event, string EventId, string CreatedAt, WebhookData? Data, string RawBody);

/// <summary>Confere os webhooks da Flare Payments.</summary>
public static class Webhooks
{
    /// <summary>Confere a assinatura e devolve o evento. Passe o corpo original, antes de converter o JSON.</summary>
    public static WebhookEvent Verify(ReadOnlySpan<byte> corpo, IEnumerable<KeyValuePair<string, string>> cabecalhos, string secret)
    {
        if (string.IsNullOrEmpty(secret)) throw new InvalidArgumentException("O secret do webhook esta vazio");
        var cab = cabecalhos.ToLookup(c => c.Key, c => c.Value, StringComparer.OrdinalIgnoreCase);
        var horario = cab["X-Flare-Timestamp"].FirstOrDefault();
        var assinatura = cab["X-Flare-Signature"].FirstOrDefault();
        if (horario is not { Length: > 0 and <= 12 } || !horario.All(char.IsAsciiDigit) || assinatura == null)
            throw new SignatureVerificationException("Cabecalho de assinatura ausente ou invalido");
        byte[] assinado = [.. Encoding.UTF8.GetBytes(horario + "."), .. corpo];
        var certa = "sha256=" + Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), assinado)).ToLowerInvariant();
        if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(certa), Encoding.UTF8.GetBytes(assinatura)))
            throw new SignatureVerificationException("A assinatura nao confere");
        if (Math.Abs(DateTimeOffset.UtcNow.ToUnixTimeSeconds() - long.Parse(horario)) > 300)
            throw new SignatureVerificationException("O horario do webhook esta fora do limite");
        try
        {
            using var j = JsonDocument.Parse(corpo.ToArray());
            var l = new Leitor(j.RootElement);
            var tipo = l.Texto("event");
            var dados = tipo is "transaction.paid" or "withdrawal.completed" or "withdrawal.failed" ? WebhookData.Ler(l.Objeto("data")) : null;
            return new(tipo, l.Texto("event_id"), l.Texto("created_at"), dados, Encoding.UTF8.GetString(corpo));
        }
        catch (Exception e) when (e is JsonException or RespostaInvalida)
        {
            throw new InvalidResponseException("Webhook invalido: " + (e is RespostaInvalida ? e.Message : "o corpo nao e JSON"));
        }
    }
}
