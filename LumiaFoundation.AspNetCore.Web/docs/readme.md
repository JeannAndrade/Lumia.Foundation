# Lumia.Foundation.AspNetCore.Web

Biblioteca com utilitários para aplicações web ASP.NET Core, incluindo autenticação de cliente, sessão e paginação via tag helper.

Desde a versão 0.33.0, o pacote depende de `Lumia.Foundation.AspNetCore`, que fornece o contrato compartilhado de health checks. Para consultar a saúde de outro serviço, use `LumiaFoundation.AspNetCore.HealthChecks.LumiaHealthCheckPaths`.

## Instalação

```bash
dotnet add package Lumia.Foundation.AspNetCore.Web
```

## Uso rápido

```csharp
using LumiaFoundation.AspNetCore.Web.Commons.Extensions;

builder.Services.AddApiSignInService();
builder.Services.AddApiRegistrationService();
```

```cshtml
@addTagHelper *, LumiaFoundation.AspNetCore.Web
```

```cshtml
<lumia-pagination page="1" total-pages="10" />
```

## Histórico de versões

### 0.33.1

- Atualizado o TargetFramework para .NET 11.
