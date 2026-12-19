# Lumia.Foundation.Core

Conjunto de classes utilitárias para projetos C#, com abstrações de domínio, provedores de data e hora e extensões de uso comum.

## Instalação

```bash
dotnet add package Lumia.Foundation.Core
```

## Recursos

* `Entity`: classe base para entidades de domínio com rastreamento de identidade e comparação por identidade de entidade.
* `IDateTimeProvider`: abstração para obter data e hora.
* `LocalDateTimeProvider`: implementação baseada em `DateTime.Now`.
* `UtcDateTimeProvider`: implementação baseada em `DateTime.UtcNow`.
* `EnumExtensions.GetDescription()`: retorna o valor de `DescriptionAttribute` de um enum, quando existir.
* `ParseHelper.ToIntOrDefault()`: converte uma string para `int` e retorna um valor padrão quando a conversão falha.
* `TextoHelper.Normalizar()`: remove acentos e converte texto para maiúsculas.
* `TextoHelper.ExtrairHashtags()`: remove hashtags do texto e as retorna em um array de saída.
* `ConfigurationHelper.GetRequired()`: obtém uma configuração obrigatória e lança uma exceção quando ela não está definida.
* `ConfigurationHelper.GetOptional`: obtém uma configuração opcional e devolve `string.Empty` caso não esteja definida.
* `DomainBaseException`: classe base para exceções específicas do domínio, sem dependência de HTTP.
* `EntityInUseException`: exceção de domínio para quando uma ação é impedida por a entidade estar em uso/referenciada.
* `CommandValidationException`: exceção lançada quando um comando falha nas validações.
* `CommandValidator.Validate()`: valida objetos usando `DataAnnotations`.
* `PagedList<T>`: página de resultados com `Page`, `PageSize`, `TotalCount` e `TotalPages`; `Map` converte os itens preservando os metadados.

## Alterações recentes

* Adicionada classe `Entity` como abstração base para entidades de domínio com rastreamento de identidade.
* Adicionadas `DomainBaseException` e `CommandValidationException` ao projeto Core.
* Adicionado `CommandValidator` para validação de comandos usando DataAnnotations.
* Removida a dependência de conceitos HTTP das exceções de domínio.
* Adicionada a classe utilitária `ParseHelper` para conversão segura de valores string para inteiros.
* Adicionado `TextoHelper` para normalização de texto sem acentos.
* Adicionado `TextoHelper.ExtrairHashtags()` para extração de hashtags do texto.
* Adicionado `ConfigurationHelper` para centralizar a leitura e validação de configurações obrigatórias.

## Histórico de versões

* 0.17.0 - Adicionado `TextoHelper.ExtrairHashtags()` para extração de hashtags do texto.
* 0.16.0 - Adicionado `TextoHelper` para normalização de texto sem acentos.
* 0.15.1 - Atualizado o TargetFramework para .NET 11.
* 0.15.0 - Adicionado getOptional a `ConfigurationHelper` para leitura e validação de configurações opcionais.
* 0.14.0 - Adicionado `ConfigurationHelper` para leitura e validação de configurações obrigatórias.
* 0.13.1 - Atualizadas as dependências de desenvolvimento e testes.
* 0.13.0 - Adicionado `PagedList<T>`, resultado paginado de consultas.
* 0.12.0 - Adicionada a exceção `EntityInUseException`, para regras de domínio que impedem uma ação porque a entidade está referenciada por outra.
* 0.11.0 - Adição da classe de validação NotEmptyGuidAttribute.
* 0.10.0 - Removido os namespaces de ValueObject, pois a validação de entrada é feita via annotations.
* 0.9.0 - Movida classe `Entity` para LumiaFoundation.Core.Domain como abstração central para entidades de domínio.
* 0.5.0 - Migração para .NET 10.0.
* 0.2.0 - Adicionado `GenericSingleValueObject`, uma classe genérica para ser base de value objects primitivos.
* 0.1.0 - Inclusão de repository pattern e DateTimeService.
