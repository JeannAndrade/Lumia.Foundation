# Lumia.Foundation.AspNetCore.Api

Biblioteca com utilitários para APIs ASP.NET Core, incluindo filtros de ação, controlador base, extensão de registro por assembly, handlers de exceção, health checks e suporte a OpenAPI/Scalar.

## Instalação

```bash
dotnet add package Lumia.Foundation.AspNetCore.Api
```

## Uso rápido

```csharp
using LumiaFoundation.AspNetCore.Api.Commons.Extensions;

builder.Services.AddServicesFromAssembly(typeof(MyService).Assembly);
builder.Services.AddValidationFilters();
builder.Services.AddExceptionHandlers();
```

## Endpoints de health checks

O contrato vive no pacote compartilhado `Lumia.Foundation.AspNetCore`.

Na versão 0.33.0, troque `LumiaFoundation.AspNetCore.Api.HealthChecks` por
`LumiaFoundation.AspNetCore.HealthChecks` e acrescente o namespace de extensões compartilhadas:

```csharp
using LumiaFoundation.AspNetCore.Api.Commons.Extensions;
using LumiaFoundation.AspNetCore.Commons.Extensions;
using LumiaFoundation.AspNetCore.HealthChecks;

var app = builder.Build();
app.MapLumiaHealthChecks();
```

## OpenAPI e Scalar

```csharp
using LumiaFoundation.AspNetCore.Api.Commons.Extensions;

builder.Services.ConfigureOpenApi(title: "Orders API", version: "v1");
var app = builder.Build();
app.MapOpenApiDevTools();
```

## Histórico de versões

### 0.33.1

- Atualizado o TargetFramework para .NET 11.
