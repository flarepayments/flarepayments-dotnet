# SDK Flare Payments para .NET

Requer .NET 8 ou superior.

> Toda chamada é real: cobrança cria Pix ou boleto e saque movimenta saldo. Use a chave de API somente no servidor.

## Instalação

```sh
dotnet add package FlarePayments
```

## Começo

```csharp
using System;
using System.Collections.Generic;
using FlarePayments;

var flare = new FlarePaymentsClient(Environment.GetEnvironmentVariable("FLARE_API_KEY")!);
```

## Cobrança

Gere um UUID para cada pedido e grave no seu banco antes de chamar. Com o mesmo `ReferenceId`, repetir a chamada devolve a cobrança que já existe. Valores em centavos.

```csharp
try
{
    var cobranca = await flare.Charges.CreateAsync(new ChargeRequest
    {
        Amount = 1000,
        PaymentMethod = "pix",
        ReferenceId = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
        Customer = new CustomerInput { Name = "Maria Silva", Email = "maria@example.com", Document = "12345678909" },
    });
    Console.WriteLine($"{cobranca.Uuid} {cobranca.PixCopyPaste}");
}
catch (UncertainResultException e)
{
    Console.WriteLine($"Resultado incerto. Repita com o mesmo ReferenceId: {e.ReferenceId}");
}
```

Sem `ReferenceId`, a biblioteca nunca repete a criação. Se você enviou `ReferenceId` e ele voltou vazio na resposta, a cobrança foi criada, mas a API não confirmou a proteção contra repetição: não repita a chamada.

## Saque

O `ReferenceId` é obrigatório e precisa ser diferente em cada saque.

```csharp
var saque = await flare.Withdrawals.CreateAsync(new PayoutRequest
{
    ReferenceId = "0b9f3c1e-5d1c-4f53-9a55-0a8f3f6f3b11",
    AmountCents = 5000,
    PixKey = "maria@example.com",
    PixKeyType = "email",
});
Console.WriteLine($"{saque.PayoutId} {saque.Status}");
```

Confira o status da resposta. Saque recusado não gera erro: ele volta como `failed`, e o valor retorna ao saldo. Para tentar de novo, use um `ReferenceId` novo.

## Listagem

As páginas são buscadas conforme o uso.

```csharp
await foreach (var c in flare.Charges.ListAllAsync(new ListFilters { Status = "paid" }))
{
    Console.WriteLine($"{c.Id} {c.Amount}");
}
```

## Webhook

Passe o corpo original, antes de converter o JSON. A biblioteca confere a assinatura e recusa avisos com mais de 5 minutos.

```csharp
static void Receber(byte[] corpo, Dictionary<string, string> cabecalhos)
{
    var evento = Webhooks.Verify(corpo, cabecalhos, Environment.GetEnvironmentVariable("FLARE_WEBHOOK_SECRET")!);
    Console.WriteLine($"{evento.Event} {evento.EventId}");
}
```

O mesmo evento pode chegar mais de uma vez: guarde o `EventId` e ignore os repetidos. Os valores do webhook vêm em reais, como `decimal`.

## Erros

| Erro | Significado |
|---|---|
| `AuthenticationException` | Chave ausente, inválida ou revogada. |
| `PermissionDeniedException` | A conta ou a chave não tem permissão. |
| `NotFoundException` | Não encontrado. |
| `ValidationException` | Dados recusados pela API. |
| `ConflictException` | Conflito com outra operação. |
| `InsufficientBalanceException` | Saldo disponível insuficiente para o saque. |
| `RejectedException` | A API respondeu que o provedor recusou o saque. |
| `RateLimitException` | Limite de requisições atingido. |
| `ServerException` | Falha da API em uma consulta. |
| `ApiConnectionException` | Falha de conexão em uma consulta. |
| `UncertainResultException` | A cobrança ou o saque pode ter sido criado. Não crie outro. |
| `ProcessingException` | O boleto existe e ainda está em registro. Repita depois com o mesmo `ReferenceId`. |
| `InvalidResponseException` | A resposta não segue o contrato da API. |
| `InvalidArgumentException` | Pedido recusado antes do envio. |
| `SignatureVerificationException` | Assinatura ou horário do webhook inválido. |

No resultado incerto, repita com o mesmo `ReferenceId` e os mesmos dados. Um `ReferenceId` novo pode cobrar ou sacar duas vezes.

Consultas são repetidas até 2 vezes em falha de conexão, limite de requisições ou erro da API. Cobrança e saque seguem a mesma regra somente com `ReferenceId`.

O .NET pode reenviar uma consulta por conta própria quando a conexão cai. Cobrança e saque nunca são reenviados assim.

Documentação da API: https://docs.flarepayments.com

## Licença

MIT. Veja o arquivo `LICENSE`.
