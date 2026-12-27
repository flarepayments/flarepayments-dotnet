using System;

namespace FlarePayments;

/// <summary>Base de todos os erros da biblioteca.</summary>
public abstract class FlarePaymentsException : Exception
{
    private protected FlarePaymentsException(string type, string mensagem, int? status, string? code, string? referenceId, int? retryAfter) : base(mensagem)
        => (Type, Status, Code, ReferenceId, RetryAfter) = (type, status, code, referenceId, retryAfter);

    public string Type { get; }
    /// <summary>Status HTTP, ou nulo quando nao houve resposta.</summary>
    public int? Status { get; }
    /// <summary>Codigo devolvido pela API. A lista pode crescer.</summary>
    public string? Code { get; }
    /// <summary>O ReferenceId do pedido, em cobranca e saque.</summary>
    public string? ReferenceId { get; }
    /// <summary>Segundos pedidos pela API antes de repetir.</summary>
    public int? RetryAfter { get; }
}
