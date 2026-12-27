// Gerado por gerador/gerar.py a partir do contrato. Nao edite.
#nullable enable
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FlarePayments;

/// <summary>Customer.</summary>
public sealed record Customer
{
    /// <summary>Nome. Vazio quando não informado.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }
    /// <summary>E-mail. Vazio quando não informado.</summary>
    [JsonPropertyName("email")]
    public required string Email { get; init; }
    /// <summary>CPF ou CNPJ. Vazio quando não informado.</summary>
    [JsonPropertyName("document")]
    public required string Document { get; init; }

    internal static Customer Ler(Leitor l) => new()
    {
        Name = l.Texto("name"),
        Email = l.Texto("email"),
        Document = l.Texto("document"),
    };
}

/// <summary>CreatedCharge.</summary>
public sealed record CreatedCharge
{
    /// <summary>success</summary>
    [JsonPropertyName("success")]
    public required bool Success { get; init; }
    /// <summary>Identificador da cobrança.</summary>
    [JsonPropertyName("uuid")]
    public required string Uuid { get; init; }
    /// <summary>Valor da cobrança. Em centavos.</summary>
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }
    /// <summary>Taxa da cobrança. Em centavos. Ausente no boleto.</summary>
    [JsonPropertyName("feeCents")]
    public long? FeeCents { get; init; }
    /// <summary>Valor líquido. Em centavos. Ausente no boleto.</summary>
    [JsonPropertyName("netCents")]
    public long? NetCents { get; init; }
    /// <summary>Expiração, ou `null`.</summary>
    [JsonPropertyName("expires_at")]
    public string? ExpiresAt { get; init; }
    /// <summary>Pix copia e cola.</summary>
    [JsonPropertyName("pix_copy_paste")]
    public string? PixCopyPaste { get; init; }
    /// <summary>Presente só quando enviado no pedido.</summary>
    [JsonPropertyName("referenceId")]
    public string? ReferenceId { get; init; }
    /// <summary>Endereço do boleto.</summary>
    [JsonPropertyName("boleto_url")]
    public string? BoletoUrl { get; init; }
    /// <summary>Linha digitável.</summary>
    [JsonPropertyName("barcode")]
    public string? Barcode { get; init; }

    internal static CreatedCharge Ler(Leitor l) => new()
    {
        Success = l.Logico("success"),
        Uuid = l.Texto("uuid"),
        Amount = l.Inteiro("amount"),
        FeeCents = l.InteiroOpcional("feeCents", false),
        NetCents = l.InteiroOpcional("netCents", false),
        ExpiresAt = l.TextoOpcional("expires_at", true),
        PixCopyPaste = l.TextoOpcional("pix_copy_paste", false),
        ReferenceId = l.TextoOpcional("referenceId", false),
        BoletoUrl = l.TextoOpcional("boleto_url", false),
        Barcode = l.TextoOpcional("barcode", false),
    };
}

/// <summary>Charge.</summary>
public sealed record Charge
{
    /// <summary>Identificador opaco. Nas consultas, use `uuid`.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }
    /// <summary>object</summary>
    [JsonPropertyName("object")]
    public required string Object { get; init; }
    /// <summary>Identificador da cobrança.</summary>
    [JsonPropertyName("uuid")]
    public required string Uuid { get; init; }
    /// <summary>Valor da cobrança. Em centavos.</summary>
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }
    /// <summary>Valor da cobrança. Em reais.</summary>
    [JsonPropertyName("amount_reais")]
    public required decimal AmountReais { get; init; }
    /// <summary>currency</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }
    /// <summary>Status da cobrança. `paid` e `paid_pending_settlement` são pagamentos confirmados; no segundo, o valor ainda não foi liberado no saldo. A lista pode crescer: trate um valor desconhecido sem falhar.</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }
    /// <summary>Método de pagamento. A lista pode crescer: trate um valor desconhecido sem falhar.</summary>
    [JsonPropertyName("payment_method")]
    public required string PaymentMethod { get; init; }
    /// <summary>Descrição.</summary>
    [JsonPropertyName("description")]
    public required string Description { get; init; }
    /// <summary>Endereço da imagem do QR Code, quando houver. Pode vir vazio.</summary>
    [JsonPropertyName("pix_qr_code")]
    public required string PixQrCode { get; init; }
    /// <summary>Pix copia e cola. No boleto, repete a linha digitável.</summary>
    [JsonPropertyName("pix_copy_paste")]
    public required string PixCopyPaste { get; init; }
    /// <summary>Endereço de pagamento, quando houver. Pode vir vazio.</summary>
    [JsonPropertyName("payment_link")]
    public required string PaymentLink { get; init; }
    /// <summary>Endereço do boleto. No Pix, pode repetir `payment_link` ou vir vazio.</summary>
    [JsonPropertyName("boleto_url")]
    public required string BoletoUrl { get; init; }
    /// <summary>`true` quando há PDF do boleto.</summary>
    [JsonPropertyName("boleto_pdf_available")]
    public required bool BoletoPdfAvailable { get; init; }
    /// <summary>Linha digitável do boleto. Vazio no Pix.</summary>
    [JsonPropertyName("barcode")]
    public required string Barcode { get; init; }
    /// <summary>Identificador na instituição de pagamento. Pode vir vazio.</summary>
    [JsonPropertyName("external_charge_id")]
    public required string ExternalChargeId { get; init; }
    /// <summary>customer</summary>
    [JsonPropertyName("customer")]
    public required Customer Customer { get; init; }
    /// <summary>Criação.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }
    /// <summary>Expiração, ou `null`.</summary>
    [JsonPropertyName("expires_at")]
    public string? ExpiresAt { get; init; }
    /// <summary>Pagamento, ou `null`.</summary>
    [JsonPropertyName("paid_at")]
    public string? PaidAt { get; init; }

    internal static Charge Ler(Leitor l) => new()
    {
        Id = l.Texto("id"),
        Object = l.Texto("object"),
        Uuid = l.Texto("uuid"),
        Amount = l.Inteiro("amount"),
        AmountReais = l.Reais("amount_reais"),
        Currency = l.Texto("currency"),
        Status = l.Texto("status"),
        PaymentMethod = l.Texto("payment_method"),
        Description = l.Texto("description"),
        PixQrCode = l.Texto("pix_qr_code"),
        PixCopyPaste = l.Texto("pix_copy_paste"),
        PaymentLink = l.Texto("payment_link"),
        BoletoUrl = l.Texto("boleto_url"),
        BoletoPdfAvailable = l.Logico("boleto_pdf_available"),
        Barcode = l.Texto("barcode"),
        ExternalChargeId = l.Texto("external_charge_id"),
        Customer = Customer.Ler(l.Objeto("customer")),
        CreatedAt = l.Texto("created_at"),
        ExpiresAt = l.TextoOpcional("expires_at", true),
        PaidAt = l.TextoOpcional("paid_at", true),
    };
}

/// <summary>ChargeDetail.</summary>
public sealed record ChargeDetail
{
    /// <summary>Identificador opaco. Nas consultas, use `uuid`.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }
    /// <summary>object</summary>
    [JsonPropertyName("object")]
    public required string Object { get; init; }
    /// <summary>Identificador da cobrança.</summary>
    [JsonPropertyName("uuid")]
    public required string Uuid { get; init; }
    /// <summary>Valor da cobrança. Em centavos.</summary>
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }
    /// <summary>Valor da cobrança. Em reais.</summary>
    [JsonPropertyName("amount_reais")]
    public required decimal AmountReais { get; init; }
    /// <summary>currency</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }
    /// <summary>Status da cobrança. `paid` e `paid_pending_settlement` são pagamentos confirmados; no segundo, o valor ainda não foi liberado no saldo. A lista pode crescer: trate um valor desconhecido sem falhar.</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }
    /// <summary>Método de pagamento. A lista pode crescer: trate um valor desconhecido sem falhar.</summary>
    [JsonPropertyName("payment_method")]
    public required string PaymentMethod { get; init; }
    /// <summary>Descrição.</summary>
    [JsonPropertyName("description")]
    public required string Description { get; init; }
    /// <summary>Endereço da imagem do QR Code, quando houver. Pode vir vazio.</summary>
    [JsonPropertyName("pix_qr_code")]
    public required string PixQrCode { get; init; }
    /// <summary>Pix copia e cola. No boleto, repete a linha digitável.</summary>
    [JsonPropertyName("pix_copy_paste")]
    public required string PixCopyPaste { get; init; }
    /// <summary>Endereço de pagamento, quando houver. Pode vir vazio.</summary>
    [JsonPropertyName("payment_link")]
    public required string PaymentLink { get; init; }
    /// <summary>Endereço do boleto. No Pix, pode repetir `payment_link` ou vir vazio.</summary>
    [JsonPropertyName("boleto_url")]
    public required string BoletoUrl { get; init; }
    /// <summary>`true` quando há PDF do boleto.</summary>
    [JsonPropertyName("boleto_pdf_available")]
    public required bool BoletoPdfAvailable { get; init; }
    /// <summary>Linha digitável do boleto. Vazio no Pix.</summary>
    [JsonPropertyName("barcode")]
    public required string Barcode { get; init; }
    /// <summary>Identificador na instituição de pagamento. Pode vir vazio.</summary>
    [JsonPropertyName("external_charge_id")]
    public required string ExternalChargeId { get; init; }
    /// <summary>customer</summary>
    [JsonPropertyName("customer")]
    public required Customer Customer { get; init; }
    /// <summary>Criação.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }
    /// <summary>Expiração, ou `null`.</summary>
    [JsonPropertyName("expires_at")]
    public string? ExpiresAt { get; init; }
    /// <summary>Pagamento, ou `null`.</summary>
    [JsonPropertyName("paid_at")]
    public string? PaidAt { get; init; }
    /// <summary>success</summary>
    [JsonPropertyName("success")]
    public required bool Success { get; init; }
    /// <summary>Campo antigo, sempre `false` nas consultas.</summary>
    [JsonPropertyName("idempotency_hit")]
    public required bool IdempotencyHit { get; init; }
    /// <summary>Igual a `uuid`.</summary>
    [JsonPropertyName("transaction_id")]
    public required string TransactionId { get; init; }
    /// <summary>Igual a `amount`. Em centavos.</summary>
    [JsonPropertyName("amount_cents")]
    public required long AmountCents { get; init; }
    /// <summary>Taxa da cobrança. Só no Pix. Em centavos.</summary>
    [JsonPropertyName("feeCents")]
    public long? FeeCents { get; init; }
    /// <summary>Valor líquido. Só no Pix. Em centavos.</summary>
    [JsonPropertyName("netCents")]
    public long? NetCents { get; init; }

    internal static ChargeDetail Ler(Leitor l) => new()
    {
        Id = l.Texto("id"),
        Object = l.Texto("object"),
        Uuid = l.Texto("uuid"),
        Amount = l.Inteiro("amount"),
        AmountReais = l.Reais("amount_reais"),
        Currency = l.Texto("currency"),
        Status = l.Texto("status"),
        PaymentMethod = l.Texto("payment_method"),
        Description = l.Texto("description"),
        PixQrCode = l.Texto("pix_qr_code"),
        PixCopyPaste = l.Texto("pix_copy_paste"),
        PaymentLink = l.Texto("payment_link"),
        BoletoUrl = l.Texto("boleto_url"),
        BoletoPdfAvailable = l.Logico("boleto_pdf_available"),
        Barcode = l.Texto("barcode"),
        ExternalChargeId = l.Texto("external_charge_id"),
        Customer = Customer.Ler(l.Objeto("customer")),
        CreatedAt = l.Texto("created_at"),
        ExpiresAt = l.TextoOpcional("expires_at", true),
        PaidAt = l.TextoOpcional("paid_at", true),
        Success = l.Logico("success"),
        IdempotencyHit = l.Logico("idempotency_hit"),
        TransactionId = l.Texto("transaction_id"),
        AmountCents = l.Inteiro("amount_cents"),
        FeeCents = l.InteiroOpcional("feeCents", false),
        NetCents = l.InteiroOpcional("netCents", false),
    };
}

/// <summary>ChargeStatus.</summary>
public sealed record ChargeStatus
{
    /// <summary>Identificador opaco. Nas consultas, use o `uuid`.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }
    /// <summary>Status da cobrança. `paid` e `paid_pending_settlement` são pagamentos confirmados; no segundo, o valor ainda não foi liberado no saldo. A lista pode crescer: trate um valor desconhecido sem falhar.</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }
    /// <summary>`true` quando o pagamento foi confirmado.</summary>
    [JsonPropertyName("paid")]
    public required bool Paid { get; init; }

    internal static ChargeStatus Ler(Leitor l) => new()
    {
        Id = l.Texto("id"),
        Status = l.Texto("status"),
        Paid = l.Logico("paid"),
    };
}

/// <summary>ChargePage.</summary>
public sealed record ChargePage
{
    /// <summary>object</summary>
    [JsonPropertyName("object")]
    public required string Object { get; init; }
    /// <summary>data</summary>
    [JsonPropertyName("data")]
    public required IReadOnlyList<Charge> Data { get; init; }
    /// <summary>has_more</summary>
    [JsonPropertyName("has_more")]
    public required bool HasMore { get; init; }
    /// <summary>url</summary>
    [JsonPropertyName("url")]
    public required string Url { get; init; }

    internal static ChargePage Ler(Leitor l) => new()
    {
        Object = l.Texto("object"),
        Data = l.Lista("data", Charge.Ler),
        HasMore = l.Logico("has_more"),
        Url = l.Texto("url"),
    };
}

/// <summary>Payout.</summary>
public sealed record Payout
{
    /// <summary>Identificador do saque.</summary>
    [JsonPropertyName("payoutId")]
    public required string PayoutId { get; init; }
    /// <summary>O valor enviado na criação. `null` em saque feito fora da API.</summary>
    [JsonPropertyName("referenceId")]
    public string? ReferenceId { get; init; }
    /// <summary>Status do saque. A lista pode crescer: trate um valor desconhecido sem falhar.</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }
    /// <summary>Valor solicitado. Em centavos.</summary>
    [JsonPropertyName("amountCents")]
    public required long AmountCents { get; init; }
    /// <summary>Taxa. Em centavos.</summary>
    [JsonPropertyName("feeCents")]
    public required long FeeCents { get; init; }
    /// <summary>Valor enviado para a chave Pix. Em centavos.</summary>
    [JsonPropertyName("netCents")]
    public required long NetCents { get; init; }
    /// <summary>Chave Pix de destino.</summary>
    [JsonPropertyName("pixKey")]
    public required string PixKey { get; init; }
    /// <summary>Tipo da chave.</summary>
    [JsonPropertyName("pixKeyType")]
    public required string PixKeyType { get; init; }
    /// <summary>Solicitação.</summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt { get; init; }

    internal static Payout Ler(Leitor l) => new()
    {
        PayoutId = l.Texto("payoutId"),
        ReferenceId = l.TextoOpcional("referenceId", true),
        Status = l.Texto("status"),
        AmountCents = l.Inteiro("amountCents"),
        FeeCents = l.Inteiro("feeCents"),
        NetCents = l.Inteiro("netCents"),
        PixKey = l.Texto("pixKey"),
        PixKeyType = l.Texto("pixKeyType"),
        CreatedAt = l.Texto("createdAt"),
    };
}

/// <summary>BalanceAmount.</summary>
public sealed record BalanceAmount
{
    /// <summary>Saldo. Em centavos.</summary>
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }
    /// <summary>currency</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    internal static BalanceAmount Ler(Leitor l) => new()
    {
        Amount = l.Inteiro("amount"),
        Currency = l.Texto("currency"),
    };
}

/// <summary>BalanceSummary.</summary>
public sealed record BalanceSummary
{
    /// <summary>Saldo disponível. Texto formatado para exibição, não use em cálculo.</summary>
    [JsonPropertyName("available_balance")]
    public required string AvailableBalance { get; init; }
    /// <summary>Saldo pendente. Texto formatado para exibição, não use em cálculo.</summary>
    [JsonPropertyName("pending_balance")]
    public required string PendingBalance { get; init; }
    /// <summary>Total recebido. Texto formatado para exibição, não use em cálculo.</summary>
    [JsonPropertyName("total_earned")]
    public required string TotalEarned { get; init; }
    /// <summary>Total sacado. Texto formatado para exibição, não use em cálculo.</summary>
    [JsonPropertyName("total_withdrawn")]
    public required string TotalWithdrawn { get; init; }
    /// <summary>currency</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    internal static BalanceSummary Ler(Leitor l) => new()
    {
        AvailableBalance = l.Texto("available_balance"),
        PendingBalance = l.Texto("pending_balance"),
        TotalEarned = l.Texto("total_earned"),
        TotalWithdrawn = l.Texto("total_withdrawn"),
        Currency = l.Texto("currency"),
    };
}

/// <summary>Balance.</summary>
public sealed record Balance
{
    /// <summary>object</summary>
    [JsonPropertyName("object")]
    public required string Object { get; init; }
    /// <summary>Saldo disponível.</summary>
    [JsonPropertyName("available")]
    public required IReadOnlyList<BalanceAmount> Available { get; init; }
    /// <summary>Saldo pendente.</summary>
    [JsonPropertyName("pending")]
    public required IReadOnlyList<BalanceAmount> Pending { get; init; }
    /// <summary>summary</summary>
    [JsonPropertyName("summary")]
    public required BalanceSummary Summary { get; init; }
    /// <summary>livemode</summary>
    [JsonPropertyName("livemode")]
    public required bool Livemode { get; init; }

    internal static Balance Ler(Leitor l) => new()
    {
        Object = l.Texto("object"),
        Available = l.Lista("available", BalanceAmount.Ler),
        Pending = l.Lista("pending", BalanceAmount.Ler),
        Summary = BalanceSummary.Ler(l.Objeto("summary")),
        Livemode = l.Logico("livemode"),
    };
}

/// <summary>TransactionFee.</summary>
public sealed record TransactionFee
{
    /// <summary>Taxa. Em centavos.</summary>
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }
    /// <summary>Igual a `amount`. Em centavos.</summary>
    [JsonPropertyName("amount_cents")]
    public required long AmountCents { get; init; }
    /// <summary>Taxa. Texto formatado para exibição, não use em cálculo.</summary>
    [JsonPropertyName("amount_label")]
    public required string AmountLabel { get; init; }
    /// <summary>Valor líquido. Em centavos.</summary>
    [JsonPropertyName("net_amount")]
    public required long NetAmount { get; init; }
    /// <summary>Igual a `net_amount`. Em centavos.</summary>
    [JsonPropertyName("net_amount_cents")]
    public required long NetAmountCents { get; init; }
    /// <summary>Valor líquido. Texto formatado para exibição, não use em cálculo.</summary>
    [JsonPropertyName("net_amount_label")]
    public required string NetAmountLabel { get; init; }

    internal static TransactionFee Ler(Leitor l) => new()
    {
        Amount = l.Inteiro("amount"),
        AmountCents = l.Inteiro("amount_cents"),
        AmountLabel = l.Texto("amount_label"),
        NetAmount = l.Inteiro("net_amount"),
        NetAmountCents = l.Inteiro("net_amount_cents"),
        NetAmountLabel = l.Texto("net_amount_label"),
    };
}

/// <summary>Transaction.</summary>
public sealed record Transaction
{
    /// <summary>Identificador opaco, usado em `starting_after`.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }
    /// <summary>Tipo. A lista pode crescer: trate um valor desconhecido sem falhar.</summary>
    [JsonPropertyName("object")]
    public required string Object { get; init; }
    /// <summary>Valor. Em centavos.</summary>
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }
    /// <summary>Igual a `amount`. Em centavos.</summary>
    [JsonPropertyName("amount_cents")]
    public required long AmountCents { get; init; }
    /// <summary>Valor. Texto formatado para exibição, não use em cálculo.</summary>
    [JsonPropertyName("amount_label")]
    public required string AmountLabel { get; init; }
    /// <summary>currency</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }
    /// <summary>Status. `succeeded` é cobrança paga ou saque concluído. A lista pode crescer: trate um valor desconhecido sem falhar.</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }
    /// <summary>Descrição.</summary>
    [JsonPropertyName("description")]
    public required string Description { get; init; }
    /// <summary>customer</summary>
    [JsonPropertyName("customer")]
    public required Customer Customer { get; init; }
    /// <summary>fee</summary>
    [JsonPropertyName("fee")]
    public required TransactionFee Fee { get; init; }
    /// <summary>Método da cobrança. Pode vir vazio.</summary>
    [JsonPropertyName("payment_method")]
    public required string PaymentMethod { get; init; }
    /// <summary>Pode vir vazio.</summary>
    [JsonPropertyName("pix_qr_code")]
    public required string PixQrCode { get; init; }
    /// <summary>Pode vir vazio.</summary>
    [JsonPropertyName("pix_copy_paste")]
    public required string PixCopyPaste { get; init; }
    /// <summary>Pode vir vazio.</summary>
    [JsonPropertyName("payment_link")]
    public required string PaymentLink { get; init; }
    /// <summary>Pode vir vazio.</summary>
    [JsonPropertyName("external_charge_id")]
    public required string ExternalChargeId { get; init; }
    /// <summary>Criação.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }
    /// <summary>Pagamento, ou `null`.</summary>
    [JsonPropertyName("paid_at")]
    public string? PaidAt { get; init; }
    /// <summary>Expiração, ou `null`.</summary>
    [JsonPropertyName("expires_at")]
    public string? ExpiresAt { get; init; }
    /// <summary>livemode</summary>
    [JsonPropertyName("livemode")]
    public required bool Livemode { get; init; }

    internal static Transaction Ler(Leitor l) => new()
    {
        Id = l.Texto("id"),
        Object = l.Texto("object"),
        Amount = l.Inteiro("amount"),
        AmountCents = l.Inteiro("amount_cents"),
        AmountLabel = l.Texto("amount_label"),
        Currency = l.Texto("currency"),
        Status = l.Texto("status"),
        Description = l.Texto("description"),
        Customer = Customer.Ler(l.Objeto("customer")),
        Fee = TransactionFee.Ler(l.Objeto("fee")),
        PaymentMethod = l.Texto("payment_method"),
        PixQrCode = l.Texto("pix_qr_code"),
        PixCopyPaste = l.Texto("pix_copy_paste"),
        PaymentLink = l.Texto("payment_link"),
        ExternalChargeId = l.Texto("external_charge_id"),
        CreatedAt = l.Texto("created_at"),
        PaidAt = l.TextoOpcional("paid_at", true),
        ExpiresAt = l.TextoOpcional("expires_at", true),
        Livemode = l.Logico("livemode"),
    };
}

/// <summary>TransactionPage.</summary>
public sealed record TransactionPage
{
    /// <summary>object</summary>
    [JsonPropertyName("object")]
    public required string Object { get; init; }
    /// <summary>data</summary>
    [JsonPropertyName("data")]
    public required IReadOnlyList<Transaction> Data { get; init; }
    /// <summary>has_more</summary>
    [JsonPropertyName("has_more")]
    public required bool HasMore { get; init; }
    /// <summary>Total encontrado com os filtros.</summary>
    [JsonPropertyName("total")]
    public required long Total { get; init; }
    /// <summary>url</summary>
    [JsonPropertyName("url")]
    public required string Url { get; init; }

    internal static TransactionPage Ler(Leitor l) => new()
    {
        Object = l.Texto("object"),
        Data = l.Lista("data", Transaction.Ler),
        HasMore = l.Logico("has_more"),
        Total = l.Inteiro("total"),
        Url = l.Texto("url"),
    };
}

/// <summary>WebhookData.</summary>
public sealed record WebhookData
{
    /// <summary>`uuid` da cobrança ou `payoutId` do saque.</summary>
    [JsonPropertyName("transaction_id")]
    public required string TransactionId { get; init; }
    /// <summary>Tipo da transação. A lista pode crescer: trate um valor desconhecido sem falhar.</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
    /// <summary>Status da transação. A lista pode crescer: trate um valor desconhecido sem falhar.</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }
    /// <summary>Valor bruto. Em reais.</summary>
    [JsonPropertyName("amount")]
    public required decimal Amount { get; init; }
    /// <summary>Taxa. Em reais.</summary>
    [JsonPropertyName("fee_amount")]
    public required decimal FeeAmount { get; init; }
    /// <summary>Valor líquido. Em reais.</summary>
    [JsonPropertyName("net_amount")]
    public required decimal NetAmount { get; init; }
    /// <summary>currency</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }
    /// <summary>Criação da transação.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }
    /// <summary>Pagamento, ou `null`.</summary>
    [JsonPropertyName("paid_at")]
    public string? PaidAt { get; init; }
    /// <summary>Saque na Flare. Ausente em saque feito fora da API.</summary>
    [JsonPropertyName("payoutId")]
    public string? PayoutId { get; init; }
    /// <summary>O valor enviado na criação. Ausente em saque feito fora da API.</summary>
    [JsonPropertyName("referenceId")]
    public string? ReferenceId { get; init; }

    internal static WebhookData Ler(Leitor l) => new()
    {
        TransactionId = l.Texto("transaction_id"),
        Type = l.Texto("type"),
        Status = l.Texto("status"),
        Amount = l.Reais("amount"),
        FeeAmount = l.Reais("fee_amount"),
        NetAmount = l.Reais("net_amount"),
        Currency = l.Texto("currency"),
        CreatedAt = l.Texto("created_at"),
        PaidAt = l.TextoOpcional("paid_at", true),
        PayoutId = l.TextoOpcional("payoutId", false),
        ReferenceId = l.TextoOpcional("referenceId", false),
    };
}

/// <summary>CustomerInput. Campo nao preenchido nao e enviado.</summary>
public sealed record CustomerInput
{
    /// <summary>Nome completo.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }
    /// <summary>E-mail.</summary>
    [JsonPropertyName("email")]
    public string? Email { get; init; }
    /// <summary>CPF ou CNPJ válido.</summary>
    [JsonPropertyName("document")]
    public string? Document { get; init; }
    /// <summary>DDD e telefone, com 10 ou 11 dígitos.</summary>
    [JsonPropertyName("phone")]
    public string? Phone { get; init; }
}

/// <summary>BillingAddress. Campo nao preenchido nao e enviado.</summary>
public sealed record BillingAddress
{
    /// <summary>CEP com 8 dígitos.</summary>
    [JsonPropertyName("zip")]
    public required string Zip { get; init; }
    /// <summary>UF com 2 letras.</summary>
    [JsonPropertyName("state")]
    public required string State { get; init; }
    /// <summary>Cidade.</summary>
    [JsonPropertyName("city")]
    public required string City { get; init; }
    /// <summary>Rua ou avenida.</summary>
    [JsonPropertyName("street")]
    public required string Street { get; init; }
    /// <summary>Bairro.</summary>
    [JsonPropertyName("neighborhood")]
    public required string Neighborhood { get; init; }
    /// <summary>Número.</summary>
    [JsonPropertyName("number")]
    public required string Number { get; init; }
    /// <summary>Complemento.</summary>
    [JsonPropertyName("complement")]
    public string? Complement { get; init; }
}

/// <summary>ChargeRequest. Campo nao preenchido nao e enviado.</summary>
public sealed record ChargeRequest
{
    /// <summary>Valor da cobrança. Mínimo de R$ 5,00. Em centavos.</summary>
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }
    /// <summary>`pix` ou `boleto`.</summary>
    [JsonPropertyName("payment_method")]
    public required string PaymentMethod { get; init; }
    /// <summary>Descrição.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }
    /// <summary>Identificador da cobrança no seu sistema. Repetir o mesmo valor com os mesmos dados devolve a cobrança existente. `null` equivale a não enviar; texto vazio é recusado.</summary>
    [JsonPropertyName("referenceId")]
    public string? ReferenceId { get; init; }
    /// <summary>Dados do pagador.</summary>
    [JsonPropertyName("customer")]
    public CustomerInput? Customer { get; init; }
    /// <summary>Dados livres do seu sistema.</summary>
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, object?>? Metadata { get; init; }
    /// <summary>Endereço de cobrança.</summary>
    [JsonPropertyName("billing_address")]
    public BillingAddress? BillingAddress { get; init; }
}

/// <summary>PayoutRequest. Campo nao preenchido nao e enviado.</summary>
public sealed record PayoutRequest
{
    /// <summary>Identificador do saque no seu sistema.</summary>
    [JsonPropertyName("referenceId")]
    public required string ReferenceId { get; init; }
    /// <summary>Valor do saque. A taxa é descontada dele. Em centavos.</summary>
    [JsonPropertyName("amountCents")]
    public required long AmountCents { get; init; }
    /// <summary>Chave Pix, no formato do tipo informado.</summary>
    [JsonPropertyName("pixKey")]
    public required string PixKey { get; init; }
    /// <summary>pixKeyType</summary>
    [JsonPropertyName("pixKeyType")]
    public required string PixKeyType { get; init; }
}

/// <summary>Chave ausente, invalida ou revogada (401).</summary>
public sealed class AuthenticationException : FlarePaymentsException
{
    internal AuthenticationException(string mensagem, int? status = null, string? code = null, string? referenceId = null, int? retryAfter = null)
        : base("authentication", mensagem, status, code, referenceId, retryAfter) { }
}

/// <summary>A conta ou a chave nao pode fazer isso (403).</summary>
public sealed class PermissionDeniedException : FlarePaymentsException
{
    internal PermissionDeniedException(string mensagem, int? status = null, string? code = null, string? referenceId = null, int? retryAfter = null)
        : base("permission", mensagem, status, code, referenceId, retryAfter) { }
}

/// <summary>Nao encontrado (404).</summary>
public sealed class NotFoundException : FlarePaymentsException
{
    internal NotFoundException(string mensagem, int? status = null, string? code = null, string? referenceId = null, int? retryAfter = null)
        : base("not_found", mensagem, status, code, referenceId, retryAfter) { }
}

/// <summary>Dados recusados (400, 413 ou 422).</summary>
public sealed class ValidationException : FlarePaymentsException
{
    internal ValidationException(string mensagem, int? status = null, string? code = null, string? referenceId = null, int? retryAfter = null)
        : base("validation", mensagem, status, code, referenceId, retryAfter) { }
}

/// <summary>Conflito com outra operacao (409).</summary>
public sealed class ConflictException : FlarePaymentsException
{
    internal ConflictException(string mensagem, int? status = null, string? code = null, string? referenceId = null, int? retryAfter = null)
        : base("conflict", mensagem, status, code, referenceId, retryAfter) { }
}

/// <summary>Saldo disponivel insuficiente para o saque.</summary>
public sealed class InsufficientBalanceException : FlarePaymentsException
{
    internal InsufficientBalanceException(string mensagem, int? status = null, string? code = null, string? referenceId = null, int? retryAfter = null)
        : base("insufficient_balance", mensagem, status, code, referenceId, retryAfter) { }
}

/// <summary>Saque recusado pela instituicao de pagamento (502).</summary>
public sealed class RejectedException : FlarePaymentsException
{
    internal RejectedException(string mensagem, int? status = null, string? code = null, string? referenceId = null, int? retryAfter = null)
        : base("rejected", mensagem, status, code, referenceId, retryAfter) { }
}

/// <summary>Limite de requisicoes por minuto (429). O pedido nao foi processado.</summary>
public sealed class RateLimitException : FlarePaymentsException
{
    internal RateLimitException(string mensagem, int? status = null, string? code = null, string? referenceId = null, int? retryAfter = null)
        : base("rate_limit", mensagem, status, code, referenceId, retryAfter) { }
}

/// <summary>Falha da API em uma consulta (5xx).</summary>
public sealed class ServerException : FlarePaymentsException
{
    internal ServerException(string mensagem, int? status = null, string? code = null, string? referenceId = null, int? retryAfter = null)
        : base("server", mensagem, status, code, referenceId, retryAfter) { }
}

/// <summary>Falha de conexao em uma consulta.</summary>
public sealed class ApiConnectionException : FlarePaymentsException
{
    internal ApiConnectionException(string mensagem, int? status = null, string? code = null, string? referenceId = null, int? retryAfter = null)
        : base("connection", mensagem, status, code, referenceId, retryAfter) { }
}

/// <summary>A cobranca ou o saque pode ter sido criado. Nao crie outro: repita com o mesmo referenceId ou consulte.</summary>
public sealed class UncertainResultException : FlarePaymentsException
{
    internal UncertainResultException(string mensagem, int? status = null, string? code = null, string? referenceId = null, int? retryAfter = null)
        : base("uncertain", mensagem, status, code, referenceId, retryAfter) { }
}

/// <summary>O boleto existe e ainda esta em registro. Repita depois com o mesmo referenceId, nunca com outro.</summary>
public sealed class ProcessingException : FlarePaymentsException
{
    internal ProcessingException(string mensagem, int? status = null, string? code = null, string? referenceId = null, int? retryAfter = null)
        : base("processing", mensagem, status, code, referenceId, retryAfter) { }
}

/// <summary>A resposta nao segue o contrato da API.</summary>
public sealed class InvalidResponseException : FlarePaymentsException
{
    internal InvalidResponseException(string mensagem, int? status = null, string? code = null, string? referenceId = null, int? retryAfter = null)
        : base("invalid_response", mensagem, status, code, referenceId, retryAfter) { }
}

/// <summary>Pedido recusado pela biblioteca, antes do envio.</summary>
public sealed class InvalidArgumentException : FlarePaymentsException
{
    internal InvalidArgumentException(string mensagem, int? status = null, string? code = null, string? referenceId = null, int? retryAfter = null)
        : base("invalid_argument", mensagem, status, code, referenceId, retryAfter) { }
}

/// <summary>Assinatura ou horario do webhook invalido.</summary>
public sealed class SignatureVerificationException : FlarePaymentsException
{
    internal SignatureVerificationException(string mensagem, int? status = null, string? code = null, string? referenceId = null, int? retryAfter = null)
        : base("signature", mensagem, status, code, referenceId, retryAfter) { }
}
